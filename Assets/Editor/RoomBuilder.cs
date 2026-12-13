using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// Builds a level in the scene out of prefabs, from its text map.
public static class RoomBuilder
{
    public static LevelRoom Build(int levelIndex, RoomPieces pieces, Vector3 position, Transform parent)
    {
        Level level = Levels.All[levelIndex];
        var root = new GameObject($"Level {levelIndex + 1} - {level.itemName}");
        root.transform.SetParent(parent);
        root.transform.position = position;
        Transform tiles = NewGroup("Tiles", root.transform);

        LevelRoom room = root.AddComponent<LevelRoom>();
        room.levelIndex = levelIndex;
        for (int y = 0; y < level.height; y++)
        {
            for (int x = 0; x < level.width; x++)
            {
                char tile = level.TileAt(new Vector2Int(x, y));
                if (tile == '#') Place(pieces.ground, tiles, x, y);
                if (tile == '^') Place(pieces.thorns, tiles, x, y);
                if (tile == 'G') room.goal = Place(pieces.creationSpot, root.transform, x, y).transform;
                if (tile == 'I') room.item = Place(pieces.items[levelIndex], root.transform, x, y).transform;
            }
        }

        var crates = new List<Transform>();
        foreach (Vector2Int place in level.crates) crates.Add(Place(pieces.crate, root.transform, place.x, place.y).transform);
        room.crates = crates.ToArray();

        room.worm = new[]
        {
            Place(pieces.wormHead, root.transform, level.start.x, level.start.y).transform,
            Place(pieces.wormMiddle, root.transform, level.start.x - 1, level.start.y).transform,
            Place(pieces.wormTail, root.transform, level.start.x - 2, level.start.y).transform,
        };
        room.friend = Place(pieces.friends[levelIndex], root.transform, level.goal.x, level.goal.y + 1);
        room.friend.SetActive(false);
        return room;
    }

    public static GameObject Place(GameObject prefab, Transform parent, float x, float y, float z = 0f)
    {
        var piece = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
        piece.transform.localPosition = new Vector3(x, y, z);
        return piece;
    }

    public static Transform NewGroup(string name, Transform parent)
    {
        var group = new GameObject(name).transform;
        group.SetParent(parent, false);
        return group;
    }
}
