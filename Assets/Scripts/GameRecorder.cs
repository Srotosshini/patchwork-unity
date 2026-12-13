using System.Collections;
using System.IO;
using Unity.Collections;
using UnityEngine;

// Plays the game by itself and saves every frame and the sound, to test all six levels and make a video. It only
// runs when the built game is started with "-record <folder>".
public class GameRecorder : MonoBehaviour
{
    const int FramesPerSecond = 30;

    public GameManager manager;

    // Each letter is a key. "x" is a losing move that gets undone.
    static readonly string[] Solutions =
    {
        "DDDDDDDDDWDWWDDD",
        "DDDDSSAAAxAAWDDDDDDDDDDDWDDWWD",
        "WWDDDWASDDWDDDWWDWDDDWAWWAWAASDWDDDDDD",
        "DDDDDDSDWDDDDWASDDDDDDWAAAAAAAAAAWAWWAA",
        "DDDDWAAAWWDDDDDDDDDDDSDDWAAWAAWWAAAAWAWWAAAAAAAA",
        "DDDDDWWDDDDWAAAAASDDDDDDDDWAAWWAAAAAAAWAASDDDWDWWDD",
    };

    string folder;
    int frame;
    BinaryWriter soundFile;
    int savedProgress;

    void Awake()
    {
        string[] arguments = System.Environment.GetCommandLineArgs();
        int at = System.Array.IndexOf(arguments, "-record");
        if (at < 0 || at + 1 >= arguments.Length) { enabled = false; return; }
        folder = arguments[at + 1];
        Directory.CreateDirectory(folder);
        Time.captureFramerate = FramesPerSecond;
        savedProgress = manager.LevelsDone;
        PlayerPrefs.DeleteAll(); // a new player, for the video. The real progress comes back at the end
        soundFile = new BinaryWriter(File.Create(Path.Combine(folder, "sound.raw")));
        Debug.Log($"SOUND {AudioSettings.outputSampleRate} {AudioSettings.speakerMode}");
        AudioRenderer.Start();
        StartCoroutine(Run());
        StartCoroutine(SaveFrames());
    }

    IEnumerator SaveFrames()
    {
        while (true)
        {
            yield return new WaitForEndOfFrame();
            Texture2D picture = ScreenCapture.CaptureScreenshotAsTexture();
            File.WriteAllBytes(Path.Combine(folder, $"{frame++:00000}.jpg"), picture.EncodeToJPG(92));
            Destroy(picture);
            if (soundFile != null) SaveSound();
        }
    }

    // The sound that belongs to this one frame.
    void SaveSound()
    {
        using var samples = new NativeArray<float>(AudioRenderer.GetSampleCountForCaptureFrame() * 2, Allocator.Temp);
        AudioRenderer.Render(samples);
        foreach (float sample in samples) soundFile.Write(sample);
    }

    IEnumerator Run()
    {
        yield return new WaitForSeconds(3.2f);
        manager.PressPlay();
        yield return new WaitForSeconds(13.6f); // the story
        for (int i = 0; i < Solutions.Length; i++)
        {
            foreach (char key in Solutions[i])
            {
                manager.player.Move(key == 'W' ? Vector2Int.up : key == 'S' || key == 'x' ? Vector2Int.down : key == 'A' ? Vector2Int.left : Vector2Int.right);
                yield return new WaitForSeconds(0.04f);
                while (manager.rooms[i].IsBusy) yield return null;
                if (key != 'x') continue;
                Debug.Log($"RESULT after the losing move: {manager.player.State.status}");
                yield return new WaitForSeconds(2.4f);
                manager.UndoDeath();
                yield return new WaitForSeconds(0.5f);
            }
            Debug.Log($"RESULT level {i + 1}: {manager.player.State.status}, levels done: {manager.LevelsDone}");
            yield return new WaitForSeconds(3f);
            manager.NextLevel();
            yield return new WaitForSeconds(0.9f);
        }
        yield return new WaitForSeconds(16.5f); // the ending
        PlayerPrefs.SetInt("patchwork-levels-done", savedProgress);
        PlayerPrefs.Save();
        File.WriteAllText(Path.Combine(folder, "done.txt"), frame.ToString());
        AudioRenderer.Stop();
        soundFile.Dispose();
        soundFile = null;
        Application.Quit();
    }
}
