using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenuSettings : MonoBehaviour
{
    [Header("Общие настройки игры")]
    [SerializeField] private TMP_Dropdown _screenDropdown;
    [SerializeField] private TMP_Text _language;


    [Header("Настройки игры")]
    // Чувствительность мыши
    [SerializeField] private Slider _mouseSensitivitySlider;
    [SerializeField] private TMP_Text _mouseSensitivityUIValue;
    // FOV (поле зрения от 3-его лица)
    [SerializeField] private Slider _fovSlider;
    [SerializeField] private TMP_Text _fovUIValue;
    // Управление блоком
    [SerializeField] private TMP_Dropdown _blockControlDropdown;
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

    public static string LanguageUI
    {
        get => Instance._language.text;
        set => Instance._language.text = value;
    }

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




    /// <summary> Настройки -> UI. Без событий, чтобы не играли звуки слайдеров. </summary>
    public static void LoadFromConfig()
    {
        SettingsData d = GameSettings.Current;
        MenuSettings m = Instance;

        m._mouseSensitivitySlider.SetValueWithoutNotify(d.MouseSensitivity);
        m._fovSlider.SetValueWithoutNotify(d.ThirdPersonView);
        m._friendlyDamage.SetIsOnWithoutNotify(d.FriendlyDamage);
        m._generalVolumeSlider.SetValueWithoutNotify(d.GeneralVolume);
        m._effectsVolumeSlider.SetValueWithoutNotify(d.EffectsVolume);
        m._musicVolumeSlider.SetValueWithoutNotify(d.MusicVolume);
        m._buttonSounds.SetIsOnWithoutNotify(d.ButtonSounds);

        m._mouseSensitivityUIValue.text = d.MouseSensitivity.ToString("F2");
        m._fovUIValue.text = d.ThirdPersonView.ToString();
        m._generalVolumeUIValue.text = d.GeneralVolume.ToString();
        m._effectsVolumeUIValue.text = d.EffectsVolume.ToString();
        m._musicVolumeUIValue.text = d.MusicVolume.ToString();

        if (m._screenDropdown != null)
        {
            int index = m._screenDropdown.options.FindIndex(o => o.text == d.Screen);
            if (index >= 0) m._screenDropdown.SetValueWithoutNotify(index);
        }

        if (m._blockControlDropdown != null) m._blockControlDropdown.SetValueWithoutNotify((int)d.BlockControl);
    }


    /// <summary> UI -> настройки (в файл не пишет). </summary>
    public static void ReadFromUI()
    {
        SettingsData d = GameSettings.Current;
        MenuSettings m = Instance;

        d.MouseSensitivity = m._mouseSensitivitySlider.value;
        d.ThirdPersonView = (int)m._fovSlider.value;
        d.FriendlyDamage = m._friendlyDamage.isOn;
        d.GeneralVolume = (int)m._generalVolumeSlider.value;
        d.EffectsVolume = (int)m._effectsVolumeSlider.value;
        d.MusicVolume = (int)m._musicVolumeSlider.value;
        d.ButtonSounds = m._buttonSounds.isOn;

        if (m._screenDropdown != null) d.Screen = m._screenDropdown.options[m._screenDropdown.value].text;
        if (m._blockControlDropdown != null) d.BlockControl = (BlockControlMethod)m._blockControlDropdown.value;
    }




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