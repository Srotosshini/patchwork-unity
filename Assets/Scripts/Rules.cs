// @role the rules: moving, pushing, falling, winning and losing
using System;
using System.Collections.Generic;
using UnityEngine;

// The rules of Patchwork. Only logic: no graphics and no keyboard.
// Positions are tiles. x goes right, y goes up, and y = 0 is the bottom row.

public enum Status { Playing, Won, Dead }
public enum MoveEventType { Blocked, Pushed, Moved, WormFell, CrateFell, Collected, Died, Won }

// One thing that happened during a move. The view plays these in order.
public struct MoveEvent
{
    public MoveEventType type;
    public Vector2Int direction;
    public int crate;      // which crate, for Pushed and CrateFell
    public int distance;   // how many tiles, for the two Fell events
    public string cause;   // "thorns" or "pit", for Died
}

public struct Crate
{
    public Vector2Int place;
    public bool lost;      // it fell out of the world
}

// A level, read from a text map. The first row is the top.
//   #  ground    .  air    S  the Worm's head (its body trails to the left)
//   I  item      C  crate  ^  thorns    G  Creation Spot
public class Level
{
    public readonly string friend;
    public readonly string itemName;
    public readonly string hint;
    public readonly int width, height;
    public readonly Vector2Int start, item, goal;
    public readonly List<Vector2Int> crates = new List<Vector2Int>();
    readonly string[] rows;

    public Level(string friend, string itemName, string hint, params string[] rows)
    {
        this.friend = friend;
        this.itemName = itemName;
        this.hint = hint;
        this.rows = rows;
        height = rows.Length;
        width = rows[0].Length;

        int starts = 0, items = 0, goals = 0;
        for (int y = 0; y < height; y++)
        {
            if (rows[y].Length != width) throw new Exception($"{friend}: row {y + 1} has the wrong width.");
        }
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                var place = new Vector2Int(x, y);
                switch (TileAt(place))
                {
                    case 'S': start = place; starts++; break;
                    case 'I': item = place; items++; break;
                    case 'G': goal = place; goals++; break;
                    case 'C': crates.Add(place); break;
                }
            }
        }
        if (starts != 1 || items != 1 || goals != 1) throw new Exception($"{friend}: needs one S, one I and one G.");
    }

    // Everything outside the map counts as empty air.
    public char TileAt(Vector2Int p)
    {
        if (p.x < 0 || p.x >= width || p.y < 0 || p.y >= height) return '.';
        return rows[height - 1 - p.y][p.x];
    }

    public bool IsSolid(Vector2Int p) => TileAt(p) == '#';

    // Left, right and top are walls. The bottom is open: that's the pit.
    public bool IsOutside(Vector2Int p) => p.x < 0 || p.x >= width || p.y >= height;
}

// Where everything is at one moment.
public class GameState
{
    public Level level;
    public Vector2Int[] worm;  // head first
    public Crate[] crates;
    public bool hasItem;
    public Status status = Status.Playing;

    public GameState(Level level)
    {
        this.level = level;
        worm = new Vector2Int[Rules.WormLength];
        for (int i = 0; i < worm.Length; i++) worm[i] = level.start + Vector2Int.left * i;
        crates = new Crate[level.crates.Count];
        for (int i = 0; i < crates.Length; i++) crates[i].place = level.crates[i];
    }

    public GameState Copy()
    {
        var copy = (GameState)MemberwiseClone();
        copy.worm = (Vector2Int[])worm.Clone();
        copy.crates = (Crate[])crates.Clone();
        return copy;
    }

    public bool IsSameAs(GameState other)
    {
        if (status != other.status || hasItem != other.hasItem) return false;
        for (int i = 0; i < worm.Length; i++) if (worm[i] != other.worm[i]) return false;
        for (int i = 0; i < crates.Length; i++)
        {
            if (crates[i].place != other.crates[i].place || crates[i].lost != other.crates[i].lost) return false;
        }
        return true;
    }
}

public static class Rules
{
    public const int WormLength = 3;

    // Plays one move. It never changes the state it was given. If nothing ended up different it
    // returns that very same state, so undo can ignore the move.
    public static GameState Step(GameState state, Vector2Int direction, List<MoveEvent> events)
    {
        events.Clear();
        if (state.status != Status.Playing) return state;

        Level level = state.level;
        Vector2Int target = state.worm[0] + direction;

        // What stops the Worm. The tail's tile is fine, because the tail moves away this turn.
        if (level.IsSolid(target) || level.IsOutside(target) || target == state.worm[1])
        {
            events.Add(new MoveEvent { type = MoveEventType.Blocked, direction = direction });
            return state;
        }

        GameState next = state.Copy();

        // Pushing a crate, sideways only.
        int pushed = CrateAt(state.crates, target);
        if (pushed != -1)
        {
            Vector2Int behind = target + direction;
            bool canPush = direction.y == 0 && !level.IsSolid(behind) && !level.IsOutside(behind)
                && CrateAt(state.crates, behind) == -1 && Array.IndexOf(state.worm, behind) == -1;
            if (!canPush)
            {
                events.Add(new MoveEvent { type = MoveEventType.Blocked, direction = direction });
                return state;
            }
            next.crates[pushed].place = behind;
            events.Add(new MoveEvent { type = MoveEventType.Pushed, crate = pushed, direction = direction });
        }

        // The head moves, and each other segment takes the place of the one in front.
        for (int i = next.worm.Length - 1; i > 0; i--) next.worm[i] = state.worm[i - 1];
        next.worm[0] = target;
        events.Add(new MoveEvent { type = MoveEventType.Moved, direction = direction });

        Settle(next, events);

        // The pit and thorns. A crate on a thorn tile keeps the Worm off that tile.
        string cause = null;
        if (IsInPit(next.worm)) cause = "pit";
        else if (Array.Exists(next.worm, p => level.TileAt(p) == '^')) cause = "thorns";
        if (cause != null)
        {
            next.status = Status.Dead;
            events.Add(new MoveEvent { type = MoveEventType.Died, cause = cause });
            return next;
        }

        // Any segment can pick up the item, but only the head can deliver it.
        if (!next.hasItem && Array.IndexOf(next.worm, level.item) != -1)
        {
            next.hasItem = true;
            events.Add(new MoveEvent { type = MoveEventType.Collected });
        }
        if (next.hasItem && next.worm[0] == level.goal)
        {
            next.status = Status.Won;
            events.Add(new MoveEvent { type = MoveEventType.Won });
        }
        return next.IsSameAs(state) ? state : next;
    }

    // Gravity: drops everything that isn't held up, one tile at a time, until nothing moves.
    static void Settle(GameState state, List<MoveEvent> events)
    {
        int wormDistance = 0;
        var crateDistance = new int[state.crates.Length];

        while (true)
        {
            FindHeld(state, out bool wormHeld, out bool[] cratesHeld);
            bool somethingFell = false;

            if (!wormHeld && !IsInPit(state.worm))
            {
                for (int i = 0; i < state.worm.Length; i++) state.worm[i].y--;
                wormDistance++;
                somethingFell = true;
            }
            for (int i = 0; i < state.crates.Length; i++)
            {
                if (state.crates[i].lost || cratesHeld[i]) continue;
                state.crates[i].place.y--;
                state.crates[i].lost = state.crates[i].place.y < 0;
                crateDistance[i]++;
                somethingFell = true;
            }
            if (!somethingFell) break;
        }

        if (wormDistance > 0) events.Add(new MoveEvent { type = MoveEventType.WormFell, distance = wormDistance });
        for (int i = 0; i < crateDistance.Length; i++)
        {
            if (crateDistance[i] > 0) events.Add(new MoveEvent { type = MoveEventType.CrateFell, crate = i, distance = crateDistance[i] });
        }
    }

    // What is held up. It starts from the ground and spreads upwards. The Worm is one piece, so one
    // held segment holds all of it, and its own segments never hold each other up.
    static void FindHeld(GameState state, out bool wormHeld, out bool[] cratesHeld)
    {
        var held = new bool[state.crates.Length];
        bool worm = false;

        bool HeldFromBelow(Vector2Int p)
        {
            Vector2Int below = p + Vector2Int.down;
            int crate = CrateAt(state.crates, below);
            return state.level.IsSolid(below) || (crate != -1 && held[crate]);
        }

        bool changed = true;
        while (changed)
        {
            changed = false;
            if (!worm && Array.Exists(state.worm, HeldFromBelow))
            {
                worm = true;
                changed = true;
            }
            for (int i = 0; i < held.Length; i++)
            {
                if (held[i] || state.crates[i].lost) continue;
                Vector2Int place = state.crates[i].place;
                bool onWorm = worm && Array.IndexOf(state.worm, place + Vector2Int.down) != -1;
                if (!HeldFromBelow(place) && !onWorm) continue;
                held[i] = true;
                changed = true;
            }
        }
        wormHeld = worm;
        cratesHeld = held;
    }

    static bool IsInPit(Vector2Int[] worm) => Array.TrueForAll(worm, p => p.y < 0);

    // Which crate is on a tile, or -1. Lost crates are gone, so they don't count.
    static int CrateAt(Crate[] crates, Vector2Int p)
    {
        for (int i = 0; i < crates.Length; i++) if (!crates[i].lost && crates[i].place == p) return i;
        return -1;
    }
}
