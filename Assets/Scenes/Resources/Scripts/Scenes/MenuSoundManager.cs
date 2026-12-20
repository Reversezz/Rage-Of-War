using System.Collections;
using UnityEngine;

public class MenuSoundManager : MonoBehaviour
{
    [SerializeField] private AudioSource _source;

    private AudioSource _musicSource; // отдельный, чтобы громкость музыки не трогала клики
    private float _musicBaseVolume;

    private void Awake()
    {
        _musicSource = gameObject.AddComponent<AudioSource>();
        _musicSource.outputAudioMixerGroup = _source.outputAudioMixerGroup;
        _musicBaseVolume = _source.volume;
    }

    public void ApplyVolume() => _musicSource.volume = _musicBaseVolume * GameSettings.MusicFactor;

    private AudioClip _lastMusic;
    private Coroutine _musicRoutine;

    public void PlaySoundEffect(AudioClip[] clips)
    {
        if (clips == null || clips.Length == 0) return;
        AudioClip clip = clips[Random.Range(0, clips.Length)];
        if (clip != null) _source.PlayOneShot(clip);
    }

    public void PlaySoundEffect(AudioClip clip)
    {
        if (clip != null) _source.PlayOneShot(clip);
    }

    /// <summary> Играет треки по кругу в случайном порядке, не повторяя только что прозвучавший. </summary>
    public void PlayMusicLoop(AudioClip[] clips)
    {
        if (clips == null || clips.Length == 0) return;
        if (_musicRoutine != null) StopCoroutine(_musicRoutine);
        _musicRoutine = StartCoroutine(MusicLoop(clips));
    }

    private IEnumerator MusicLoop(AudioClip[] clips)
    {
        while (true)
        {
            AudioClip next = PickNext(clips);
            _lastMusic = next;

            _musicSource.clip = next;
            _musicSource.Play();

            yield return null; // isPlaying становится true только после этого кадра
            yield return new WaitWhile(() => _musicSource.isPlaying);
        }
    }

    private AudioClip PickNext(AudioClip[] clips)
    {
        if (clips.Length == 1) return clips[0];

        AudioClip next;
        do { next = clips[Random.Range(0, clips.Length)]; }
        while (next == _lastMusic);
        return next;
    }
}
