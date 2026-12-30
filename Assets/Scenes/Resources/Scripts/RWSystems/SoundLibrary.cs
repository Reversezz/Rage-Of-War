using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class SoundLibrary
{
    // Получаем все звуки из папок, где путь к каждой из них указан параметром path в LoadAll
    public static AudioClip[] Footsteps => Resources.LoadAll<AudioClip>("Sounds/Footsteps");
    public static AudioClip[] DeathScreams => Resources.LoadAll<AudioClip>("Sounds/DeathScreams");
    public static AudioClip FallToGround => Resources.LoadAll<AudioClip>("Sounds/FallToGround")[0];
    public static AudioClip SwordSlash => Resources.LoadAll<AudioClip>("Sounds/SwordSlashes")[0];
    public static AudioClip[] ShieldBlocks => Resources.LoadAll<AudioClip>("Sounds/ShieldBlock");



    // Звуки меню
    public static AudioClip[] MenuMusics => Resources.LoadAll<AudioClip>("Sounds/Menu/Music/MenuMusic");
    public static AudioClip BattleMusic => Resources.LoadAll<AudioClip>("Sounds/Menu/Music/BattleMusic")[0];

    public static AudioClip HoverButtonSound => Resources.LoadAll<AudioClip>("Sounds/Menu/ButtonSelect")[0];
    public static AudioClip ClickButtonSound => Resources.LoadAll<AudioClip>("Sounds/Menu/ButtonPressed")[0];
    public static AudioClip SliderMoveSound => Resources.LoadAll<AudioClip>("Sounds/Menu/SliderMove")[0];

        

    /// <summary> Возвращает рандомный звук из выбранного массива звуков </summary>
    public static AudioClip GetRandom(AudioClip[] clips)
    {
        if (clips != null)
        {
            if (clips.Length == 1) return clips[0];
            else if (clips.Length > 1) return clips[Random.Range(0, clips.Length)];
        }
        return null;
    }


    /// <summary> Звук издан: тип и тот, кто его издал (позиция берётся у него). </summary>
    public static event Action<SoundType, BaseWarriorAgent> SoundWasPlayed;
    
    public static void Emit(SoundType type, BaseWarriorAgent source) => SoundWasPlayed?.Invoke(type, source);

    public enum SoundType
    {
        // Мир
        Footstep,

        // Боевые
        SwordSlash,
        ShieldBlock,
        DeathScream,
        FallToGround
    }

    /// <summary> Возвращает громкость звука, который прозвучал в мире. </summary>
    public static float GetSoundVolumeFromHisType(SoundType soundType)
    {
        return soundType switch
        {
            SoundType.Footstep => 5f,
            SoundType.SwordSlash => 15f,
            SoundType.ShieldBlock => 25f,
            SoundType.DeathScream => 50f,
            SoundType.FallToGround => 15f,

            _ => 0f,
        };
    }
}