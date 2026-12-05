using UnityEngine;

public class MenuSoundManager : MonoBehaviour
{
    [SerializeField] private AudioSource _source;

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
}
