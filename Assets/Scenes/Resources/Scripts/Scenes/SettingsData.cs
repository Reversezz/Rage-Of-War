using UnityEngine;

public enum BlockControlMethod { Invalid = -1, ViewDirection, Automatic } // порядок = порядок пунктов в dropdown

/// <summary> Только данные настроек и значения по умолчанию. </summary>
public class SettingsData
{
    public string Screen = "1920 x 1080";
    public string Language = "Russian";

    public float MouseSensitivity = 0.5f;
    public int ThirdPersonView = 70;
    public BlockControlMethod BlockControl = BlockControlMethod.ViewDirection;
    public bool FriendlyDamage = true;

    public int GeneralVolume = 100;
    public int EffectsVolume = 100;
    public int MusicVolume = 100;
    public bool ButtonSounds = true;

    public void Clamp()
    {
        MouseSensitivity = Mathf.Clamp01(MouseSensitivity);
        ThirdPersonView = Mathf.Clamp(ThirdPersonView, 50, 100);
        GeneralVolume = Mathf.Clamp(GeneralVolume, 0, 100);
        EffectsVolume = Mathf.Clamp(EffectsVolume, 0, 100);
        MusicVolume = Mathf.Clamp(MusicVolume, 0, 100);
    }
}
