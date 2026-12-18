using System;
using System.Collections.Generic;
using UnityEngine;

public enum Sound
{
    Laser, 
    BombLaunch, 
    BombExplosion, 
    BarrelRoll, 
    PlayerHit, 
    Collision,
    EnemyShoot, 
    EnemyHit, 
    EnemyExplosion, 
    KamikazeWarning, 
    ShieldHit,
    ShieldBreak, 
    Pickup, 
    Checkpoint, 
    GameOver
}

public static class Sfx
{
    static AudioSource source;
    static readonly Dictionary<Sound, AudioClip> clips = new();
    static readonly Dictionary<Sound, float> nextPlay = new();

    public static void Init(AudioSource output, AudioClip[] sounds)
    {
        source = output;
        clips.Clear();
        nextPlay.Clear();
        foreach (AudioClip clip in sounds)
            if (clip && Enum.TryParse(clip.name, out Sound sound))
                clips[sound] = clip;
    }

    public static void Play(Sound sound, float volume = 1f)
    {
        if (!source || Time.timeScale == 0f || !clips.TryGetValue(sound, out AudioClip clip)) return;

        // Merge simultaneous hits and volleys. Let each warning finish.
        if (nextPlay.TryGetValue(sound, out float next) && Time.time < next) return;
        nextPlay[sound] = Time.time + (sound == Sound.KamikazeWarning ? clip.length : 0.06f);
        source.PlayOneShot(clip, volume);
    }
}
