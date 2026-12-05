using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class MenuController : MonoBehaviour
{
    public MenuSoundManager _soundManager;

        
    public static event Action OnSettingsChanged;

    // Весит на кнопке выхода из главных настроек. Это для сохранения настроек в конфиг
    public static void InvokeSettingsChangeEvent() => OnSettingsChanged?.Invoke();

    private void Start()
    {
        // После возврата из боя курсор должен быть виден
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        _soundManager.PlaySoundEffect(SoundLibrary.MenuMusic2);

        // Подписки (настройки игры)
        MenuSettings.MouseSensitivitySlider.onValueChanged.AddListener(OnMouseSensitivityChanged);
        MenuSettings.FOVSlider.onValueChanged.AddListener(OnFOVChanged);

        // Подписки (настройки звука)
        MenuSettings.GeneralVolumeSlider.onValueChanged.AddListener(OnGeneralVolumeChanged);
        MenuSettings.EffectsVolumeSlider.onValueChanged.AddListener(OnEffectsVolumeChanged);
        MenuSettings.MusicVolumeSlider.onValueChanged.AddListener(OnMusicVolumeChanged);

        // Подписки (настройка команды)
        MenuTeamSettings.WarriorsCountSlider.onValueChanged.AddListener(OnWarriorsCountChanged);
    }
    

    public void PlayGame()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        SceneManager.LoadScene(RWScene.BattleMap1);
    }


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

    public void OnWarriorsCountChanged(float value)
    {
        if (IsVisualValueChanged(MenuTeamSettings.WarriorsCountUIValue, ((int)value).ToString())) PlaySliderSoundSafely(SoundLibrary.SliderMoveSound);
        MenuTeamSettings.WarriorsCountUIValue = ((int)value).ToString();
    }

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


    //private void ChangeSliderValue(string UIvalue, float newUIValue, string valueFormat = "")
    //{
    //    if (MenuSettings.ButtonSounds.isOn)
    //    {
    //        if (IsVisualValueChanged(UIvalue, newUIValue.ToString(valueFormat)))
    //        {
    //            PlaySoundSafely(SoundLibrary.SliderMoveSound);
    //        }
    //    }

    //    UIvalue = newUIValue.ToString(valueFormat);
    //}

    private bool IsVisualValueChanged(string pastValue, string newValue) => pastValue != newValue;
}   