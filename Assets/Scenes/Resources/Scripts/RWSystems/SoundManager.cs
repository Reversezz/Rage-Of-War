using UnityEngine;

public class SoundManager : MonoBehaviour
{
    private PlayerAgent playerAgent;

    public BaseWarriorAgent agent;
    private void Start()
    {
        if (agent == null) agent = GetComponent<BaseWarriorAgent>();
        if (playerAgent == null) playerAgent = FindAnyObjectByType<PlayerAgent>();
    }

    [Header("Шаги")]
    [SerializeField] private float _walkStride = 0.75f;   // метров на шаг при ходьбе
    [SerializeField] private float _runStride = 1.3f;     // при беге
    [SerializeField] private float _runSpeedThreshold = 2.8f;
    [SerializeField, Range(0.3f, 0.9f)] private float _debounceFactor = 0.6f;
    [SerializeField] private float _minClipWeight = 0.1f;

    private float _lastStepTime = -10f;

    private void OnFootstep(AnimationEvent e)
    {
        if (agent == null || agent.IsDead) return;

        // Клипы с почти нулевым весом в блендинге (например, idle) игнорируем
        if (e.animatorClipInfo.weight < _minClipWeight) return;

        float speed = agent.Speed;
        if (speed < 0.2f) return; // стоим на месте, событие от затухающей анимации

        // Ожидаемое время между шагами при текущей скорости
        float stride = speed > _runSpeedThreshold ? _runStride : _walkStride;
        float expectedInterval = stride / speed;
        float minInterval = Mathf.Clamp(expectedInterval * _debounceFactor, 0.12f, 0.6f);

        // Событие слишком близко к предыдущему: это дубль от второго клипа
        if (Time.time - _lastStepTime < minInterval) return;
        _lastStepTime = Time.time;

        AudioClip clip = SoundLibrary.GetRandom(SoundLibrary.Footsteps);
        if (clip == null) return;

        // Звук прозвучал в мире
        SoundLibrary.Emit(SoundLibrary.SoundType.Footstep, agent);
        AudioSource.PlayClipAtPoint(clip, agent.Position, agent.GetSoundVolumeFromDistance(playerAgent, SoundLibrary.SoundType.Footstep, Random.Range(0.3f, 0.5f)) * GameSettings.EffectsFactor);
    }

    private void OnDeathScream()
    {
        AudioClip clip = SoundLibrary.GetRandom(SoundLibrary.DeathScreams);
        if (clip == null) return;

        SoundLibrary.Emit(SoundLibrary.SoundType.DeathScream, agent);
        AudioSource.PlayClipAtPoint(clip, agent.Position, agent.GetSoundVolumeFromDistance(playerAgent, SoundLibrary.SoundType.Footstep, 0.45f) * GameSettings.EffectsFactor);
    }

    private void OnFallToGround()
    {
        AudioClip clip = SoundLibrary.FallToGround;
        if (clip == null) return;

        SoundLibrary.Emit(SoundLibrary.SoundType.FallToGround, agent);
        AudioSource.PlayClipAtPoint(clip, agent.Position, agent.GetSoundVolumeFromDistance(playerAgent, SoundLibrary.SoundType.Footstep, 0.76f) * GameSettings.EffectsFactor);
    }
}