using System;
using System.Collections;
using UnityEngine;

// @role the ending: the friends stack up and the Worm climbs out
// @calls GameUI SoundPlayer LevelCamera
// @tune hopSeconds:float:0.2-1.5:how long each friend's jump takes
// @tune climbSeconds:float:1-8:how long the Worm's climb takes
// A short film. The friends jump on top of each other, and the tower is just tall enough.
public class EndingStage : MonoBehaviour
{
    [SerializeField] float hopSeconds = 0.6f;
    [SerializeField] float climbSeconds = 3.2f;

    public Transform[] friends;
    public Transform[] worm;
    public float towerX = 7f;
    public float windowX = 10.5f;

    public IEnumerator Play(LevelCamera cam, GameUI ui, SoundPlayer sound)
    {
        gameObject.SetActive(true);
        var friendHome = Array.ConvertAll(friends, f => f.localPosition);
        for (int i = 0; i < worm.Length; i++) worm[i].localPosition = OnPath(-i);
        cam.ShowPlace(transform.position + new Vector3(5f, 3.3f), new Vector2(15f, 10f));

        ui.ShowCaption("Everyone was awake, but the window was still so high...");
        yield return new WaitForSeconds(2.6f);
        ui.ShowCaption("So they made a tower!");
        for (int i = 0; i < friends.Length; i++)
        {
            Vector3 top = new Vector3(towerX, i, 0f);
            for (float t = 0f; t < 1f;)
            {
                t = Mathf.Min(1f, t + Time.deltaTime / hopSeconds);
                friends[i].localPosition = Vector3.Lerp(friendHome[i], top, Mathf.SmoothStep(0f, 1f, t))
                    + Vector3.up * Mathf.Sin(Mathf.PI * t) * 1.5f;
                yield return null;
            }
            sound.Play("land");
            cam.Shake(0.04f);
        }

        ui.ShowCaption("Up, up, up...");
        float distance = towerX - 1f + friends.Length + (windowX - towerX + 1f); // along, up, and to the window
        for (float t = 0f; t < 1f;)
        {
            t = Mathf.Min(1f, t + Time.deltaTime / climbSeconds);
            for (int i = 0; i < worm.Length; i++) worm[i].localPosition = OnPath(distance * t - i);
            yield return null;
        }
        sound.Play("win");
        ui.ShowCaption("...and out into the sunshine, all together.");
        yield return new WaitForSeconds(3f);
        ui.ShowCaption("");
    }

    // The way the Worm goes: along the floor, up beside the tower, over the top, to the window.
    Vector3 OnPath(float distance)
    {
        float wall = towerX - 1f;
        if (distance < wall) return new Vector3(distance, 0f, 0f);
        distance -= wall;
        if (distance < friends.Length) return new Vector3(wall, distance, 0f);
        return new Vector3(wall + distance - friends.Length, friends.Length, 0f);
    }
}
