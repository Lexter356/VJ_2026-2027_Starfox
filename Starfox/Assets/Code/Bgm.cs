using UnityEngine;

public static class Bgm
{
    const float Volume = 0.35f;
    static AudioSource normal, radio;

    public static void SetRadio(bool enabled)
    {
        if (!normal)
        {
            var player = new GameObject("BGM");
            Object.DontDestroyOnLoad(player);
            normal = player.AddComponent<AudioSource>();
            normal.clip = Resources.Load<AudioClip>("Hyperdrive");
            normal.loop = true;
            normal.volume = Volume;
            
            radio = player.AddComponent<AudioSource>();
            radio.clip = Resources.Load<AudioClip>("Hyperdrive-Radio");
            radio.loop = true;
            radio.volume = Volume - 0.2f;

            double start = AudioSettings.dspTime + 0.2;
            normal.PlayScheduled(start);
            radio.PlayScheduled(start);
        }

        normal.mute = enabled;
        radio.mute = !enabled;
    }
}
