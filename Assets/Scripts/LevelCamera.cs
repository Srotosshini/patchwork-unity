using UnityEngine;

// @role frames the whole level and drifts towards the Worm
// @calls LevelRoom
// @tune fieldOfView:float:15-60:small looks flat, big looks deep
// @tune margin:float:0-4:empty tiles around the level
// @tune drift:float:0-3:how far the camera leans towards the Worm
// @tune followSpeed:float:0.5-10:how quickly it does that
// Keeps the whole level on screen, whatever shape the window is.
[RequireComponent(typeof(Camera))]
public class LevelCamera : MonoBehaviour
{
    [SerializeField] float fieldOfView = 25f;
    [SerializeField] float margin = 0.75f;
    [SerializeField] float drift = 0.8f;
    [SerializeField] float followSpeed = 2f;

    // What to show: a level, or any other spot (the start screen and the ending).
    LevelRoom room;
    Vector3 centre;
    Vector2 size = Vector2.one;

    Camera cam;
    Vector3 offset;
    float shake;

    void Awake() => cam = GetComponent<Camera>();

    public void Shake(float amount) => shake = amount;

    public void ShowRoom(LevelRoom newRoom)
    {
        room = newRoom;
        centre = room.Centre;
        size = new Vector2(room.Level.width, room.Level.height);
        offset = Vector3.zero;
    }

    public void ShowPlace(Vector3 newCentre, Vector2 newSize)
    {
        room = null;
        centre = newCentre;
        size = newSize;
    }

    void LateUpdate()
    {
        float halfHeight = Mathf.Max(size.y / 2f + margin, (size.x / 2f + margin) / cam.aspect);
        float distance = 0.5f + halfHeight / Mathf.Tan(fieldOfView * 0.5f * Mathf.Deg2Rad);

        Vector3 head = room != null ? room.worm[0].position - centre : Vector3.zero;
        Vector3 wanted = new Vector3(Mathf.Clamp(head.x / size.x, -0.5f, 0.5f), Mathf.Clamp(head.y / size.y, -0.5f, 0.5f)) * (2f * drift);
        offset = Vector3.Lerp(offset, wanted, 1f - Mathf.Exp(-followSpeed * Time.deltaTime));
        shake *= Mathf.Exp(-Time.deltaTime * 11f);

        cam.fieldOfView = fieldOfView;
        transform.position = centre + Vector3.back * distance + offset;
        transform.LookAt(centre);
        transform.position += new Vector3(Mathf.Sin(Time.time * 90f), Mathf.Sin(Time.time * 110f + 1.3f)) * shake;
    }
}
