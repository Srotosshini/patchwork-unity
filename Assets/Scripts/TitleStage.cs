using UnityEngine;

// @role the start screen's 3D name, Worm and friends
// @tune bobHeight:float:0-0.5:how far the letters float up and down
// @tune bobSpeed:float:0-5:how fast they do it
// The room on the start screen. Friends the player hasn't woken yet stay craft objects.
public class TitleStage : MonoBehaviour
{
    [SerializeField] float bobHeight = 0.07f;
    [SerializeField] float bobSpeed = 1.6f;

    public Transform[] letters;
    public Transform[] worm;
    public GameObject[] asleep;  // in level order
    public GameObject[] awake;
    public Vector2 viewSize = new Vector2(15f, 9.6f);

    Vector3[] letterHome;
    float shownAt;

    public Vector3 Centre => transform.position + Vector3.up * 2.9f;

    void Awake()
    {
        letterHome = new Vector3[letters.Length];
        for (int i = 0; i < letters.Length; i++) letterHome[i] = letters[i].localPosition;
    }

    public void Show(int levelsDone)
    {
        gameObject.SetActive(true);
        shownAt = Time.time;
        for (int i = 0; i < awake.Length; i++)
        {
            awake[i].SetActive(i < levelsDone);
            asleep[i].SetActive(i >= levelsDone);
        }
    }

    void Update()
    {
        for (int i = 0; i < letters.Length; i++)
        {
            float t = Mathf.Clamp01((Time.time - shownAt - 0.3f - i * 0.08f) / 0.9f); // one twirl each, in a wave
            letters[i].localPosition = letterHome[i] + Vector3.up * bobHeight * Mathf.Sin(Time.time * bobSpeed + i * 0.7f);
            letters[i].localRotation = Quaternion.Euler(0f, 360f * Mathf.SmoothStep(0f, 1f, t), 0f);
        }
        for (int i = 0; i < awake.Length; i++)
        {
            awake[i].transform.localRotation = Quaternion.Euler(0f, 0f, 5f * Mathf.Sin(Time.time * 3f + i));
        }
        for (int i = 0; i < worm.Length; i++)
        {
            float breath = 1f + 0.03f * Mathf.Sin(Time.time * 2f - i * 0.9f);
            worm[i].localScale = new Vector3(breath, 1f / breath, breath);
        }
    }
}
