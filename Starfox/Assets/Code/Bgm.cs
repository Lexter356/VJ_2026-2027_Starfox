using UnityEngine;

public static class Bgm
{
    const float Volume = 0.35f;
    const float RadioVolume = 0.15f;
    static AudioSource normal, radio;

    // switch tracks without restarting the song
    public static void SetRadioMode(bool enabled)
    {   
        // init audio sources
        if (!normal)
        {
            var musicPlayer = new GameObject("BGM");
            Object.DontDestroyOnLoad(musicPlayer); // keep music playing across scenes

            // normal bgm
            normal = musicPlayer.AddComponent<AudioSource>();
            normal.clip = Resources.Load<AudioClip>("Hyperdrive");
            normal.loop = true;
            normal.volume = Volume;
            
            // radiomode bgm
            radio = musicPlayer.AddComponent<AudioSource>();
            radio.clip = Resources.Load<AudioClip>("Hyperdrive-Radio");
            radio.loop = true;
            radio.volume = RadioVolume;

            // schedule both tracks on the same audio clock to keep them in sync
            double start = AudioSettings.dspTime + 0.3; // offset
            normal.PlayScheduled(start);
            radio.PlayScheduled(start);
        }

        // switcher
        normal.mute = enabled; 
        radio.mute = !enabled;
    }
}
