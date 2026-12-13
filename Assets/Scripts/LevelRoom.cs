using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// @role shows one level and animates every move
// @calls Rules Levels
// @tune stepSeconds:float:0.05-0.4:how long one step takes
// @tune fallSeconds:float:0.02-0.2:how long falling one tile takes
// @tune humpHeight:float:0-0.5:how much the Worm humps up while it walks
// @tune leanDegrees:float:0-60:how far the head turns towards a move
// One level in the scene. The rules decide what happens, and this moves the objects to match.
public class LevelRoom : MonoBehaviour
{
    [Header("Feel")]
    [SerializeField] float stepSeconds = 0.13f;
    [SerializeField] float fallSeconds = 0.06f;
    [SerializeField] float humpHeight = 0.14f;
    [SerializeField] float leanDegrees = 28f;

    [Header("Filled in by the room builder")]
    public int levelIndex;
    public Transform[] worm;     // head first
    public Transform[] crates;
    public Transform item;
    public Transform goal;
    public GameObject friend;    // appears when the item is delivered

    static readonly Vector3 Carried = new Vector3(0f, 0.85f, 0f); // above the middle of the Worm

    float lean;

    public Level Level => Levels.All[levelIndex];
    public bool IsBusy { get; private set; }

    public Vector3 Centre => transform.TransformPoint(new Vector3((Level.width - 1) / 2f, (Level.height - 1) / 2f, 0f));

    // On top of the Worm's head, and a bit in front, so a low ceiling can't hide it.
    Vector3 FriendHome => At(Level.goal) + new Vector3(0f, 1f, -0.95f);

    static Vector3 At(Vector2Int tile) => new Vector3(tile.x, tile.y, 0f);

    // Puts everything in its place at once, without animating.
    public void Show(GameState state)
    {
        StopAllCoroutines();
        IsBusy = false;
        for (int i = 0; i < worm.Length; i++)
        {
            worm[i].gameObject.SetActive(true);
            worm[i].localPosition = At(state.worm[i]);
            worm[i].localScale = Vector3.one;
        }
        for (int i = 0; i < crates.Length; i++)
        {
            crates[i].gameObject.SetActive(!state.crates[i].lost);
            crates[i].localPosition = At(state.crates[i].place);
        }
        item.gameObject.SetActive(state.status != Status.Won);
        item.localPosition = state.hasItem ? worm[1].localPosition + Carried : At(Level.item);
        friend.SetActive(state.status == Status.Won);
        friend.transform.localPosition = FriendHome;
        friend.transform.localScale = Vector3.one;
        friend.transform.localRotation = Quaternion.identity;
    }

    public void Play(GameState before, GameState after, List<MoveEvent> events)
    {
        StopAllCoroutines();
        StartCoroutine(Animate(before, after, events.ToArray()));
    }

    IEnumerator Animate(GameState before, GameState after, MoveEvent[] events)
    {
        IsBusy = true;
        bool moved = false;
        int wormFall = 0;
        var crateFall = new int[crates.Length];
        Vector2Int direction = Vector2Int.zero;
        foreach (MoveEvent e in events)
        {
            if (e.type == MoveEventType.Moved) { moved = true; direction = e.direction; }
            if (e.type == MoveEventType.WormFell) wormFall = e.distance;
            if (e.type == MoveEventType.CrateFell) crateFall[e.crate] = e.distance;
            if (e.type == MoveEventType.Blocked) yield return Nudge(e.direction);
        }
        if (!moved) { IsBusy = false; yield break; }
        lean = direction.x;

        // First the step itself. Where each thing is before it falls is its last place, plus the fall.
        for (float t = 0f; t < 1f;)
        {
            t = Mathf.Min(1f, t + Time.deltaTime / stepSeconds);
            float ease = Mathf.SmoothStep(0f, 1f, t);
            for (int i = 0; i < worm.Length; i++)
            {
                // When the Worm climbs too high and drops straight back, "after" is where it started.
                Vector2Int stepTo = i == 0 ? before.worm[0] + direction : before.worm[i - 1];
                float hump = direction.y == 0 ? humpHeight * Mathf.Sin(Mathf.PI * t) * (i == 1 ? 1f : 0.4f) : 0f;
                worm[i].localPosition = Vector3.Lerp(At(before.worm[i]), At(stepTo), ease) + Vector3.up * hump;
            }
            for (int i = 0; i < crates.Length; i++)
            {
                Vector3 stepTo = At(after.crates[i].place) + Vector3.up * crateFall[i];
                crates[i].localPosition = Vector3.Lerp(At(before.crates[i].place), stepTo, ease);
            }
            if (before.hasItem) item.localPosition = worm[1].localPosition + Carried;
            yield return null;
        }

        // Then everything that isn't held up falls.
        int furthest = wormFall;
        foreach (int distance in crateFall) furthest = Mathf.Max(furthest, distance);
        var wormFrom = new Vector3[worm.Length];
        for (int i = 0; i < worm.Length; i++) wormFrom[i] = worm[i].localPosition;
        for (float fallen = 0f; fallen < furthest;)
        {
            fallen = Mathf.Min(furthest, fallen + Time.deltaTime / fallSeconds);
            for (int i = 0; i < worm.Length; i++) worm[i].localPosition = wormFrom[i] + Vector3.down * Mathf.Min(fallen, wormFall);
            for (int i = 0; i < crates.Length; i++)
            {
                Vector3 top = At(after.crates[i].place) + Vector3.up * crateFall[i];
                crates[i].localPosition = top + Vector3.down * Mathf.Min(fallen, crateFall[i]);
            }
            if (before.hasItem) item.localPosition = worm[1].localPosition + Carried;
            yield return null;
        }

        for (int i = 0; i < crates.Length; i++) crates[i].gameObject.SetActive(!after.crates[i].lost);
        if (after.status == Status.Dead) yield return Vanish();
        else if (after.status == Status.Won) yield return WakeFriend();
        else if (after.hasItem && !before.hasItem) yield return PickUp();
        IsBusy = false;
    }

    // Bumping into something: a small push and back.
    IEnumerator Nudge(Vector2Int direction)
    {
        Vector3 from = worm[0].localPosition;
        for (float t = 0f; t < 1f; t += Time.deltaTime / stepSeconds)
        {
            worm[0].localPosition = from + At(direction) * (0.12f * Mathf.Sin(Mathf.PI * t));
            yield return null;
        }
        worm[0].localPosition = from;
    }

    IEnumerator PickUp()
    {
        Vector3 from = item.localPosition;
        for (float t = 0f; t < 1f;)
        {
            t = Mathf.Min(1f, t + Time.deltaTime / 0.22f);
            item.localPosition = Vector3.Lerp(from, worm[1].localPosition + Carried, t) + Vector3.up * Mathf.Sin(Mathf.PI * t) * 0.6f;
            yield return null;
        }
    }

    IEnumerator Vanish()
    {
        for (float t = 0f; t < 1f; t += Time.deltaTime / 0.5f)
        {
            foreach (Transform part in worm) part.localScale = Vector3.one * (1f - t);
            yield return null;
        }
        foreach (Transform part in worm) part.gameObject.SetActive(false);
    }

    // The item grows into a friend.
    IEnumerator WakeFriend()
    {
        item.gameObject.SetActive(false);
        friend.SetActive(true);
        Vector3 place = FriendHome;
        for (float t = 0f; t < 1f; t += Time.deltaTime / 0.6f)
        {
            friend.transform.localScale = Vector3.one * Mathf.SmoothStep(0.2f, 1f, t);
            friend.transform.localPosition = place + Vector3.up * Mathf.Sin(Mathf.PI * t) * 0.7f;
            yield return null;
        }
        friend.transform.localScale = Vector3.one;
        friend.transform.localPosition = place;
    }

    void Update()
    {
        // The head eases back to looking forward after each move, and the Worm breathes.
        if (!IsBusy) lean = Mathf.MoveTowards(lean, 0f, Time.deltaTime * 2f);
        worm[0].localRotation = Quaternion.Euler(0f, -leanDegrees * lean, 0f);
        if (friend.activeSelf && !IsBusy) friend.transform.localRotation = Quaternion.Euler(0f, 0f, 6f * Mathf.Sin(Time.time * 5f));
    }
}
