using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class MenuController : MonoBehaviour
{
    public static MenuController Instance { get; private set; }
    private void Awake() => Instance = this;


    public RWSoundManager _soundManager;
        
    public static event Action OnSettingsChanged;

    // Весит на кнопке выхода из главных настроек. Это для сохранения настроек в конфиг
    public static void InvokeSettingsChangeEvent() => OnSettingsChanged?.Invoke();


    private void Start()
    {
        // После возврата из боя курсор должен быть виден
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        MenuSettings.LoadFromConfig(); // до подписок
        RefreshLanguageButton();
        OnSettingsChanged += SaveSettings;

        _soundManager.ApplyMusicVolume();
        _soundManager.PlayMusicLoop(SoundLibrary.MenuMusics);

        // Подписки (настройки игры)
        MenuSettings.MouseSensitivitySlider.onValueChanged.AddListener(OnMouseSensitivityChanged);
        MenuSettings.FOVSlider.onValueChanged.AddListener(OnFOVChanged);

        // Подписки (настройки звука)
        MenuSettings.GeneralVolumeSlider.onValueChanged.AddListener(OnGeneralVolumeChanged);
        MenuSettings.EffectsVolumeSlider.onValueChanged.AddListener(OnEffectsVolumeChanged);
        MenuSettings.MusicVolumeSlider.onValueChanged.AddListener(OnMusicVolumeChanged);

        // Громкость слышно сразу, пока тянешь слайдер
        MenuSettings.GeneralVolumeSlider.onValueChanged.AddListener(PreviewVolume);
        MenuSettings.EffectsVolumeSlider.onValueChanged.AddListener(PreviewVolume);
        MenuSettings.MusicVolumeSlider.onValueChanged.AddListener(PreviewVolume);

        // Подписки (настройка команды)
        TeamInfoUI.WarriorsCountChanged += OnWarriorsCountChanged;

        // Подписки (настройки персонажа игрока)
        PlayerEditor.HeightNumChanged += OnHeightNumChanged;
        PlayerEditor.SkinNumChanged += OnSkinNumChanged;
        PlayerEditor.HairsNumChanged += OnHairsNumChanged;
        PlayerEditor.BeardsNumChanged += OnBeardsNumChanged;
        PlayerEditor.HairColorsNumChanged += OnHairColorsNumChanged;
    }
        

    private void OnDestroy()
    {
        TeamInfoUI.WarriorsCountChanged -= OnWarriorsCountChanged;
        OnSettingsChanged -= SaveSettings; // событие статическое, без отписки переживёт сцену
    }

    private void SaveSettings()
    {
        string oldScreen = GameSettings.Current.Screen;

        MenuSettings.ReadFromUI();
        GameSettings.Save();
        GameSettings.ApplyAudio();
        if (oldScreen != GameSettings.Current.Screen) GameSettings.ApplyScreen();
    }

    private void PreviewVolume(float _)
    {
        MenuSettings.ReadFromUI();
        GameSettings.ApplyAudio();
        _soundManager.ApplyMusicVolume();
    }

    private void OnEnable() => Localization.LanguageChanged += RefreshLanguageButton;
    private void OnDisable() => Localization.LanguageChanged -= RefreshLanguageButton;

    private void RefreshLanguageButton() => MenuSettings.LanguageUI = Localization.LanguageDisplayName;

    public void OnLanguageSelected(string language)
    {        
        Localization.SetLanguage(language);
        GameSettings.Current.Language = Localization.Language;
    }   


    public void PlayGame()
    {
        // Нужны минимум две команды, иначе победа засчитается сразу
        if (TeamInfoUI.Teams.Count < 2) return;

        MatchSettings.Teams.Clear();
        foreach (TeamInfoUI team in TeamInfoUI.Teams)
            MatchSettings.Teams.Add(new MatchSettings.TeamConfig(team.GetTeamMaterial(), team.WarriorsCount));

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        SceneManager.LoadScene(RWScene.BattleMap1);
    }

    public void ExitGame() => Application.Quit();


    public void OnGithubButtonPressed() => Application.OpenURL("https://github.com/Reversezz");
    public void OnBoostyButtonPressed() => Application.OpenURL("https://boosty.to/reversezz");
    public void OnDonationalertsButtonPressed() => Application.OpenURL("https://dalink.to/reversezz");



    // ЗВУКИ МЕНЮ

    public void OnButtonHover_SoundEffect() => PlayButtonSoundSafely(SoundLibrary.HoverButtonSound);
    public void OnButtonClick_SoundEffect() => PlayButtonSoundSafely(SoundLibrary.ClickButtonSound);
    

    public void OnMouseSensitivityChanged(float value) //=> ChangeSliderValue(MenuSettings.MouseSensitivityUIValue, value, valueFormat: "F2");
    {
        if (IsVisualValueChanged(MenuSettings.MouseSensitivityUIValue, value.ToString("F2"))) PlaySliderSoundSafely(SoundLibrary.SliderMoveSound);
        MenuSettings.MouseSensitivityUIValue = value.ToString("F2"); // float формат с визуально двумя знаками после запятой
    }
    public void OnFOVChanged(float value)
    {
        if (IsVisualValueChanged(MenuSettings.FOVUIValue, ((int)value).ToString())) PlaySliderSoundSafely(SoundLibrary.SliderMoveSound);
        MenuSettings.FOVUIValue = ((int)value).ToString(); // int формат, целое число или цифра
    }

    public void OnGeneralVolumeChanged(float value)
    {
        if (IsVisualValueChanged(MenuSettings.GeneralVolumeUIValue, ((int)value).ToString())) PlaySliderSoundSafely(SoundLibrary.SliderMoveSound);
        MenuSettings.GeneralVolumeUIValue = ((int)value).ToString();
    }
    public void OnEffectsVolumeChanged(float value)
    {
        if (IsVisualValueChanged(MenuSettings.EffectsVolumeUIValue, ((int)value).ToString())) PlaySliderSoundSafely(SoundLibrary.SliderMoveSound);
        MenuSettings.EffectsVolumeUIValue = ((int)value).ToString();
    }
    public void OnMusicVolumeChanged(float value)
    {
        if (IsVisualValueChanged(MenuSettings.MusicVolumeUIValue, ((int)value).ToString())) PlaySliderSoundSafely(SoundLibrary.SliderMoveSound);
        MenuSettings.MusicVolumeUIValue = ((int)value).ToString();
    }

    public void OnWarriorsCountChanged() => PlaySliderSoundSafely(SoundLibrary.SliderMoveSound);

    public void OnHairColorsNumChanged() => PlaySliderSoundSafely(SoundLibrary.SliderMoveSound);
    public void OnBeardsNumChanged() => PlaySliderSoundSafely(SoundLibrary.SliderMoveSound);
    public void OnHairsNumChanged() => PlaySliderSoundSafely(SoundLibrary.SliderMoveSound);
    public void OnSkinNumChanged() => PlaySliderSoundSafely(SoundLibrary.SliderMoveSound);
    public void OnHeightNumChanged() => PlaySliderSoundSafely(SoundLibrary.SliderMoveSound);


    // Методы обработчики

    private void PlayButtonSoundSafely(AudioClip clip)
    {
        if (MenuSettings.ButtonSounds.isOn) _soundManager.PlaySoundEffect(clip);
    }

    private float _lastTickTime;
    private void PlaySliderSoundSafely(AudioClip audioClip)
    {
        if (Time.unscaledTime - _lastTickTime < 0.075f) return;
        _lastTickTime = Time.unscaledTime;

        if (MenuSettings.ButtonSounds.isOn) _soundManager.PlaySoundEffect(audioClip);
    }

    private bool IsVisualValueChanged(string pastValue, string newValue) => pastValue != newValue;
}   