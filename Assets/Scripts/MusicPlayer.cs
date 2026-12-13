using UnityEngine;

// @role the background music: a slow music-box tune, made by the code
// @tune volume:float:0-1:how loud the music is
// @tune tempo:float:50-110:beats per minute
// Same chords as the browser version. The tune is made once when the game starts, then it loops.
[RequireComponent(typeof(AudioSource))]
public class MusicPlayer : MonoBehaviour
{
    [SerializeField] float volume = 0.8f;
    [SerializeField] float tempo = 72f;

    const int SampleRate = 22050;
    const int Rounds = 3; // the 8 chords play this many times, with a new melody each time

    // One chord per bar, as piano key numbers (60 is middle C). The first number is the bass.
    static readonly int[][] Bars =
    {
        new[] { 41, 53, 57, 60, 64 }, new[] { 38, 50, 53, 57, 60 }, new[] { 34, 46, 50, 53, 57 }, new[] { 36, 48, 52, 55, 57 },
        new[] { 41, 53, 57, 60, 64 }, new[] { 33, 45, 48, 52, 55 }, new[] { 34, 46, 50, 53, 57 }, new[] { 36, 48, 52, 55, 60 },
    };
    static readonly int[] Scale = { 72, 74, 76, 77, 79, 81, 84, 86 }; // the notes the melody can use

    AudioSource source;
    float[] samples;

    void Awake()
    {
        MakeTune();
        AudioClip clip = AudioClip.Create("music", samples.Length, 1, SampleRate, false);
        clip.SetData(samples, 0);
        source = GetComponent<AudioSource>();
        source.clip = clip;
        source.loop = true;
        source.volume = volume;
        source.Play();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.M)) source.mute = !source.mute;
    }

    void MakeTune()
    {
        float eighth = 60f / tempo / 2f;
        var random = new System.Random(6);
        samples = new float[(int)(eighth * 8 * Bars.Length * Rounds * SampleRate)];
        int last = 4; // a place in Scale. The melody moves in small steps from here

        for (int bar = 0; bar < Bars.Length * Rounds; bar++)
        {
            int[] chord = Bars[bar % Bars.Length];
            float start = bar * 8 * eighth;
            for (int i = 1; i < chord.Length; i++) AddNote(chord[i], start, eighth * 8 + 0.6f, 0.035f, 0.9f);
            AddNote(chord[0], start, eighth * 4.4f, 0.09f, 0.05f);
            AddNote(chord[0] + 12, start + eighth * 4, eighth * 3, 0.04f, 0.05f);

            for (int i = 0; i < 8; i++)
            {
                bool onBeat = i % 2 == 0;
                if (i > 0 && random.NextDouble() > (onBeat ? 0.55 : 0.2)) continue;
                if (bar % 4 == 3 && i > 4) continue; // a breath at the end of each phrase
                last = NextNote(last, chord, onBeat, random);
                AddNote(Scale[last], start + i * eighth, 1.4f, 0.07f, 0.01f);
                AddNote(Scale[last] + 12, start + i * eighth, 0.5f, 0.012f, 0.01f); // a little shine
            }
        }
    }

    // A small step up or down. On the beat it has to be a note from the chord.
    static int NextNote(int last, int[] chord, bool onBeat, System.Random random)
    {
        for (int tries = 0; tries < 20; tries++)
        {
            int place = Mathf.Clamp(last + random.Next(-2, 3), 0, Scale.Length - 1);
            if (!onBeat || System.Array.Exists(chord, note => note % 12 == Scale[place] % 12)) return place;
        }
        return last;
    }

    // A soft tone that rises for "attack" seconds and then fades away.
    void AddNote(int note, float start, float length, float loudness, float attack)
    {
        float pitch = 440f * Mathf.Pow(2f, (note - 69) / 12f);
        int first = (int)(start * SampleRate);
        for (int i = 0; i < length * SampleRate; i++)
        {
            float t = i / (float)SampleRate;
            float fade = t < attack ? t / attack : Mathf.Exp(-6f * (t - attack) / (length - attack));
            fade *= Mathf.Min(1f, (length - t) * 50f); // no click at the end
            // Notes near the end ring on into the start, so the loop has no gap.
            samples[(first + i) % samples.Length] += loudness * fade * Mathf.Sin(2f * Mathf.PI * pitch * t);
        }
    }
}
