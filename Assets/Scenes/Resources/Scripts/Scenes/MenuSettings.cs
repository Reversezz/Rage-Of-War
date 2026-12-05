using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenuSettings : MonoBehaviour
{
    [Header("Настройки игры")]
    // Чувствительность мыши
    [SerializeField] private Slider _mouseSensitivitySlider;
    [SerializeField] private TMP_Text _mouseSensitivityUIValue;
    // FOV (поле зрения от 3-его лица)
    [SerializeField] private Slider _fovSlider;
    [SerializeField] private TMP_Text _fovUIValue;
    // Дружеский урон
    [SerializeField] private Toggle _friendlyDamage;

    
    [Header("Настройки звука")]
    // Общая громкость
    [SerializeField] private Slider _generalVolumeSlider;
    [SerializeField] private TMP_Text _generalVolumeUIValue;
    // Громкость звуковых эффектов
    [SerializeField] private Slider _effectsVolumeSlider;
    [SerializeField] private TMP_Text _effectsVolumeUIValue;
    // Громкость музыки
    [SerializeField] private Slider _musicVolumeSlider;
    [SerializeField] private TMP_Text _musicVolumeUIValue;
    // Звуки взаимодействия с элементами меню
    [SerializeField] private Toggle _buttonSounds;


    [Header("Настройки команд")]
    [SerializeField] private MenuTeamSettings _teamSettings;



    private static MenuSettings Instance;
    private MenuSettings() => Instance = this;



    // - - -  НАСТРОЙКИ  - - -

    public MenuTeamSettings TeamSettings => _teamSettings;

    // --- НАСТРОЙКИ ИГРЫ ---

    // Чувствительность мыши
    public static Slider MouseSensitivitySlider => Instance._mouseSensitivitySlider;
    public static float MouseSensitivityValue => Instance._mouseSensitivitySlider.value;

    // FOV (поле зрения от 3-его лица)
    public static Slider FOVSlider => Instance._fovSlider;
    public static int FOVValue => (int) Instance._fovSlider.value;

    // Вкл/Откл дружеского урона (проверять bool значение FriendlyDamage.isOn)
    public static Toggle FriendlyDamage => Instance._friendlyDamage;


    // --- НАСТРОЙКИ ЗВУКА ---

    // Общая громкость
    public static Slider GeneralVolumeSlider => Instance._generalVolumeSlider;
    public static int GeneralVolumeValue => (int) Instance._generalVolumeSlider.value;

    // Громкость звуковых эффектов
    public static Slider EffectsVolumeSlider => Instance._effectsVolumeSlider;
    public static int EffectsVolumeValue => (int) Instance._effectsVolumeSlider.value;

    // Громкость музыки
    public static Slider MusicVolumeSlider => Instance._musicVolumeSlider;
    public static int MusicVolumeValue => (int) Instance._musicVolumeSlider.value;

    // Вкл/Откл звуков в меню (проверять bool значение ButtonSounds.isOn)
    public static Toggle ButtonSounds => Instance._buttonSounds;

    


    // - - -  UI  - - -
    

    // --- НАСТРОЙКИ ИГРЫ ---

    /// <summary> Визуальное значение слайдера чувствительности мыши в настройках. </summary>
    public static string MouseSensitivityUIValue 
    {
        get => Instance._mouseSensitivityUIValue.text;
        set { if (value == MouseSensitivityValue.ToString("F2")) Instance._mouseSensitivityUIValue.text = value; }
    }

    /// <summary> Визуальное значение слайдера FOV в настройках. </summary>
    public static string FOVUIValue
    {
        get => Instance._fovUIValue.text;
        set { if (value == FOVValue.ToString()) Instance._fovUIValue.text = value; }
    }


    // --- НАСТРОЙКИ ЗВУКА ---

    /// <summary> Визуальное значение слайдера общей громкости в настройках. </summary>
    public static string GeneralVolumeUIValue
    {
        get => Instance._generalVolumeUIValue.text;
        set { if (value == GeneralVolumeValue.ToString()) Instance._generalVolumeUIValue.text = value; }
    }

    /// <summary> Визуальное значение слайдера громкости звуковых эффектов в настройках. </summary>
    public static string EffectsVolumeUIValue
    {
        get => Instance._effectsVolumeUIValue.text;
        set { if (value == EffectsVolumeValue.ToString()) Instance._effectsVolumeUIValue.text = value; }
    }

    /// <summary> Визуальное значение слайдера громкости музыки в настройках. </summary>
    public static string MusicVolumeUIValue
    {
        get => Instance._musicVolumeUIValue.text;
        set { if (value == MusicVolumeValue.ToString()) Instance._musicVolumeUIValue.text = value; }
    }

}