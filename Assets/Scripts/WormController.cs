using System;
using System.Collections.Generic;
using UnityEngine;

// @role the player: turns keys into moves, undo and restart
// @calls Rules LevelRoom
// @tune firstRepeatDelay:float:0.1-0.6:hold a key this long before the Worm keeps walking
// @tune repeatDelay:float:0.05-0.4:time between steps while a key is held
// The player. Keys become moves, the rules say what each move does, and the room shows it.
public class WormController : MonoBehaviour
{
    [SerializeField] float firstRepeatDelay = 0.24f;
    [SerializeField] float repeatDelay = 0.15f;

    public bool controlEnabled;
    public event Action<MoveEvent> Happened;

    public LevelRoom Room { get; private set; }
    public GameState State { get; private set; }
    public int Moves => history.Count;

    readonly Stack<GameState> history = new Stack<GameState>(); // earlier states, for undo
    readonly List<MoveEvent> events = new List<MoveEvent>();
    Vector2Int heldDirection;
    float nextRepeat;

    public void EnterRoom(LevelRoom room)
    {
        Room = room;
        Restart();
    }

    public void Restart()
    {
        history.Clear();
        State = new GameState(Room.Level);
        Room.Show(State);
    }

    public void Undo()
    {
        if (history.Count == 0) return;
        State = history.Pop();
        Room.Show(State);
    }

    public void Move(Vector2Int direction)
    {
        GameState before = State;
        GameState after = Rules.Step(before, direction, events);
        if (after != before)
        {
            history.Push(before);
            State = after;
        }
        Room.Play(before, after, events);
        foreach (MoveEvent e in events.ToArray()) Happened?.Invoke(e);
    }

    void Update()
    {
        if (!controlEnabled || Room == null) return;
        if (Input.GetKeyDown(KeyCode.R)) { Restart(); return; }
        if (Input.GetKeyDown(KeyCode.Z)) { Undo(); return; }

        Vector2Int pressed = PressedDirection();
        if (pressed != Vector2Int.zero)
        {
            heldDirection = pressed;
            nextRepeat = Time.time + firstRepeatDelay;
            TryMove();
        }
        else if (heldDirection != Vector2Int.zero && IsHeld(heldDirection))
        {
            if (Time.time < nextRepeat) return;
            nextRepeat = Time.time + repeatDelay;
            TryMove();
        }
        else heldDirection = Vector2Int.zero;
    }

    void TryMove()
    {
        // A quick second tap finishes the last step straight away, so no key press gets lost.
        if (Room.IsBusy) Room.Show(State);
        Move(heldDirection);
    }

    static Vector2Int PressedDirection()
    {
        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) return Vector2Int.up;
        if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow)) return Vector2Int.down;
        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow)) return Vector2Int.left;
        if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow)) return Vector2Int.right;
        return Vector2Int.zero;
    }

    static bool IsHeld(Vector2Int d)
    {
        if (d == Vector2Int.up) return Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow);
        if (d == Vector2Int.down) return Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow);
        if (d == Vector2Int.left) return Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow);
        return Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow);
    }
}
