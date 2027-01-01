using UnityEngine;

// ======
//  СЛУХ
// ======
public partial class Agent
{
    private void OnSoundHeard(SoundLibrary.SoundType type, BaseWarriorAgent source)
    {
        if (IsDead || source == null || source == this) return;

        bool deathSound = type == SoundLibrary.SoundType.DeathScream || type == SoundLibrary.SoundType.FallToGround;

        // Свои и мёртвые не интересны. Исключение: крики смерти и падение (даже союзник за спиной — повод оглянуться)
        if (!deathSound && (source.IsDead || source.Team == Team)) return;

        Vector3 toSource = source.transform.position - transform.position;
        toSource.y = 0f;
        float distance = toSource.magnitude;

        // 1f = 1 метр: слышим только в радиусе звука
        if (distance > SoundLibrary.GetSoundVolumeFromHisType(type)) return;

        // Источник в зоне зрения — им займётся RayCast
        bool inView = distance <= _rayCast.ViewDistance
                   && Vector3.Angle(transform.forward, toSource) <= _rayCast.ViewAngle * 0.5f;
        if (inView) return;

        // Шаги можно и не заметить; бой и крики слышно всегда
        if (type == SoundLibrary.SoundType.Footstep && Random.value > _agentCognitiveAbilities.Perception / 100f) return;

        // Уже в бою: звуки не отвлекают, спину врагу не подставляем. Ударят — сработает OnAttackedBy
        if (TargetAgent != null) return;

        Log($"услышал {type} на {distance:F1} м, иду проверить");
        _hearing.Hear(source.transform.position, RollReactionTime());
    }

    private void SwitchTarget(BaseWarriorAgent newTarget)
    {
        TargetAgent = newTarget;
        EndDefense();                          // старые решения защиты относились к прошлому врагу
        StartAttackCooldown(0.3f);
        if (IsReadyTriggered) CancelAny(); // как в LoseTarget: не зависаем в замахе
        _targetLockedUntil = BattleManager.Instance.BattleTime + TargetLockTime;
    }

    /// <summary> Нет цели. Приоритет: звук → осмотр местности → стоим (врагов не осталось). </summary>
    private void Investigate(float dt, float gravityY)
    {
        if (controller.enabled == false) return;

        MovementControlFlags = MovementControlFlags.Idle;
        Vector3 forward = transform.forward;

        if (_hearing.Tick(dt))
        {
            // Услышал: идём к источнику (код как раньше)
            _search.Reset();

            Vector3 toPoint = _hearing.Point - transform.position;
            toPoint.y = 0f;
            float dist = toPoint.magnitude;

            if (dist <= _investigateStopDistance)
            {
                _hearing.Cancel(); // дошли, никого не нашли
            }
            else
            {
                Vector3 dir = toPoint / dist;
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), dt * _hearingTurnSpeed);

                if (Vector3.Angle(transform.forward, dir) < 25f)
                    MovementControlFlags = dist >= 7f ? MovementControlFlags.RunForward : MovementControlFlags.MoveForward;

                forward = dir;
            }
        }
        else if (!_hearing.IsActive)
        {
            // Звуков нет и цели нет: осматриваемся (или стоим, если враги кончились)
            _search.Tick(dt);

            MovementControlFlags = _search.Flags;
            _locomotion.MoveSpeed = MoveSpeed; // медленно; Movement вернёт скорость на следующем тике

            if (_search.TurnSpeed != 0f) transform.Rotate(0f, _search.TurnSpeed * dt, 0f);
            forward = transform.forward;
        }
        // иначе: слышал звук, но ещё «осознаёт» его (реакция), просто замирает

        _locomotion.Tick(dt, MovementControlFlags, forward, gravityY);
    }
}