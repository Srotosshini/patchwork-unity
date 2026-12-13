using UnityEngine;

// @role the set of prefabs that rooms are built from
// The list of prefabs a room is made of. Swap the list and the same levels get a new look.
[CreateAssetMenu(menuName = "Patchwork/Room Pieces")]
public class RoomPieces : ScriptableObject
{
    public GameObject ground, thorns, crate, creationSpot;
    public GameObject wormHead, wormMiddle, wormTail;
    public GameObject[] items;    // one per level, in level order
    public GameObject[] friends;  // what each item turns into
}
