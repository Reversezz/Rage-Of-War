using Unity.VectorGraphics;
using UnityEditor;
using UnityEngine;

public class SoundLibrary
{
    // Получаем все звуки из папок, где путь к каждой из них указан параметром path в LoadAll
    public static AudioClip[] Footsteps => Resources.LoadAll<AudioClip>("Sounds/Footsteps");
    public static AudioClip[] DeathScreams => Resources.LoadAll<AudioClip>("Sounds/DeathScreams");
    public static AudioClip[] FallsToGround => Resources.LoadAll<AudioClip>("Sounds/FallToGround");
    
    public static AudioClip[] SwordSlashes => Resources.LoadAll<AudioClip>("Sounds/SwordSlashes");
    public static AudioClip[] ShieldBlocks => Resources.LoadAll<AudioClip>("Sounds/ShieldBlock");



    // Звуки меню
    public static AudioClip MenuMusic1 => Resources.LoadAll<AudioClip>("Sounds/Menu/Music")[0];
    public static AudioClip MenuMusic2 => Resources.LoadAll<AudioClip>("Sounds/Menu/Music")[1];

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
}