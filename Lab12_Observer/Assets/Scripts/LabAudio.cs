using UnityEngine;

internal static class LabAudio
{
    public static AudioClip Tone(string title, float frequency, float seconds)
    {
        const int rate = 22050;
        var samples = new float[Mathf.CeilToInt(seconds * rate)];
        for (int i = 0; i < samples.Length; i++)
        {
            float time = (float)i / rate;
            float envelope = Mathf.Clamp01(time * 35f) * Mathf.Clamp01((seconds - time) * 12f);
            samples[i] = Mathf.Sin(2 * Mathf.PI * frequency * time) * envelope * 0.16f;
        }

        AudioClip clip = AudioClip.Create(title, samples.Length, 1, rate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}

