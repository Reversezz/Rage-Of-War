using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    public MenuSoundManager _soundManager;

    private void Start()
    {
        // после возврата из боя курсор должен быть виден
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }


    public void Play()
    {
        Cursor.visible = false;
        SceneManager.LoadScene("BattleMap1");
    }


    public void OnGithubButtonPressed() => Application.OpenURL("https://github.com/Reversezz");
    public void OnBoostyButtonPressed() => Application.OpenURL("https://boosty.to/reversezz");
    public void OnDonationalertsButtonPressed() => Application.OpenURL("https://dalink.to/reversezz");



    // ЗВУКИ
    public void OnButtonHover_SoundEffect()
    {
        AudioClip[] clip = SoundLibrary.HoverButtonSound;
        if (clip == null) return;

        _soundManager.PlaySoundEffect(clip);
    }

    public void OnButtonClick_SoundEffect()
    {
        AudioClip[] clip = SoundLibrary.ClickButtonSound;
        if (clip == null) return;

        _soundManager.PlaySoundEffect(clip);
    }
}
