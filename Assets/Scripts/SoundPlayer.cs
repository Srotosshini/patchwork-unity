using System.Collections.Generic;
using UnityEngine;

// @role soft music-box sounds, made by the code
// @tune volume:float:0-1:how loud every sound is
// All the sounds are little bell notes made here, so there are no sound files.
[RequireComponent(typeof(AudioSource))]
public class SoundPlayer : MonoBehaviour
{
    [SerializeField] float volume = 0.35f;

    const int SampleRate = 44100;
    AudioSource source;
    readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();

    void Awake()
    {
        source = GetComponent<AudioSource>();
        // Each sound is a few notes: how high (in Hz), and when they start (in seconds).
        clips["step"] = Notes(0.12f, (330f, 0f));
        clips["bump"] = Notes(0.12f, (160f, 0f));
        clips["push"] = Notes(0.2f, (196f, 0f), (220f, 0.05f));
        clips["land"] = Notes(0.18f, (147f, 0f));
        clips["pickup"] = Notes(0.5f, (659f, 0f), (880f, 0.09f), (1109f, 0.18f));
        clips["lose"] = Notes(0.7f, (392f, 0f), (330f, 0.16f), (262f, 0.32f));
        clips["win"] = Notes(1.2f, (523f, 0f), (659f, 0.12f), (784f, 0.24f), (1047f, 0.38f), (1319f, 0.54f));
        clips["button"] = Notes(0.2f, (784f, 0f));
    }

    public void Play(string name)
    {
        if (clips.TryGetValue(name, out AudioClip clip)) source.PlayOneShot(clip, volume);
    }

    static AudioClip Notes(float seconds, params (float pitch, float start)[] notes)
    {
        var samples = new float[(int)((seconds + 0.4f) * SampleRate)];
        foreach ((float pitch, float start) in notes)
        {
            for (int i = (int)(start * SampleRate); i < samples.Length; i++)
            {
                float t = i / (float)SampleRate - start;
                float fade = Mathf.Min(t * 200f, 1f) * Mathf.Exp(-t * 9f);
                samples[i] += fade * 0.3f * (Mathf.Sin(2f * Mathf.PI * pitch * t) + 0.25f * Mathf.Sin(4f * Mathf.PI * pitch * t));
            }
        }
        for (int i = 1; i <= 800; i++) samples[samples.Length - i] *= i / 800f; // no click at the end
        AudioClip clip = AudioClip.Create("notes", samples.Length, 1, SampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}
