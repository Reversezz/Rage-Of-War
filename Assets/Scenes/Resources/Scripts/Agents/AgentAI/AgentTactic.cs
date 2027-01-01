using UnityEngine;

/// <summary> Выбор цели и боевое движение. </summary>
public partial class Agent
{
    private const float TargetSearchRadius = 300f;
    private const float RunToTargetDistance = 13f;   // дальше этого до цели бежим
    private const int MaxAttackersPerTarget = 4;

    private bool _chasing;
    private const float ChaseStartDistance = 2.5f;

    // Держимся своих
    private const float Leash = 4f;                  // дозволенное расстояние до ближайших союзников
    private const float LeashBack = Leash * 0.6f;    // отходим, пока не окажемся настолько близко
    private const float RunStart = Leash * 3f;       // крайний случай: бежим спиной к врагу
    private const float RunStop = Leash * 2f;        // дальше снова идём шагом
    private const int AnchorAllies = 3;              // по скольким ближайшим союзникам считаем "своих"

    private enum Cohesion { Free, WalkBack, RunBack }
    private Cohesion _cohesion = Cohesion.Free;

    private static readonly Vector3[] _nearestPositions = new Vector3[AnchorAllies];
    private static readonly float[] _nearestSqr = new float[AnchorAllies];

    private Vector3 _faceDirection; // zero — смотрим на цель
    private float _nextTargetSearch;

    private void SelectTarget()
    {
        if (BattleManager.Instance.BattleTime < _nextTargetSearch) return;
        _nextTargetSearch = BattleManager.Instance.BattleTime + 0.5f;
        if (TargetAgent != null && (this.InAttackAction() || BattleManager.Instance.BattleTime < _targetLockedUntil)) return;

        BaseWarriorAgent best = null;
        float bestScore = float.MaxValue;
        float currentScore = float.MaxValue;

        foreach (BaseAgent agent in AllAgents)
        {
            var enemy = (BaseWarriorAgent)agent;
            if (!enemy.IsAlive || enemy.Team == Team) continue;

            float distance = Vector3.Distance(transform.position, enemy.transform.position);
            if (distance > TargetSearchRadius) continue;

            // score не меньше distance: такой враг лучшим уже не станет, атакующих не считаем
            if (distance >= bestScore && enemy != TargetAgent) continue;

            int attackers = CountAttackers(enemy);
            float score = distance + attackers * 1.5f;
            // занятого берём, только если свободных нет
            if (attackers >= MaxAttackersPerTarget) score += 20f;

            if (enemy == TargetAgent) currentScore = score;
            if (score < bestScore) { best = enemy; bestScore = score; }
        }

        if (best == null || best == TargetAgent) return;

        if (TargetAgent == null)
        {
            TargetAgent = best;
            _hearing.Cancel();
            _targetLockedUntil = BattleManager.Instance.BattleTime + TargetLockTime;
        }
        else if (bestScore < currentScore * 0.7f) SwitchTarget(best);
    }

    private int CountAttackers(BaseWarriorAgent enemy)
    {
        int count = 0;
        foreach (BaseAgent agent in AllAgents)
            if (agent is Agent ally && ally != this && ally.IsAlive && ally.Team == Team && ally.TargetAgent == enemy)
                count++;
        return count;
    }

    /// <summary> Центр нескольких ближайших живых союзников. false — союзников не осталось. </summary>
    private bool TryGetAlliesCenter(out Vector3 center)
    {
        int count = 0;

        foreach (BaseAgent agent in AllAgents)
        {
            var ally = (BaseWarriorAgent)agent;
            if (ally == this || !ally.IsAlive || ally.Team != Team) continue;

            Vector3 position = ally.transform.position;
            float sqr = (position - transform.position).sqrMagnitude;
            if (count == AnchorAllies && sqr >= _nearestSqr[AnchorAllies - 1]) continue;

            // вставка в отсортированный по расстоянию список
            int i = count < AnchorAllies ? count++ : AnchorAllies - 1;
            for (; i > 0 && _nearestSqr[i - 1] > sqr; i--)
            {
                _nearestSqr[i] = _nearestSqr[i - 1];
                _nearestPositions[i] = _nearestPositions[i - 1];
            }
            _nearestSqr[i] = sqr;
            _nearestPositions[i] = position;
        }

        center = Vector3.zero;
        if (count == 0) return false;

        for (int i = 0; i < count; i++) center += _nearestPositions[i];
        center /= count;
        return true;
    }

    private void UpdateCohesion(bool hasAllies, float toAllies, float toEnemy)
    {
        // Союзников нет или враг уже рядом: дерёмся, спину не показываем
        if (!hasAllies || toEnemy <= AwarenessDistance) _cohesion = Cohesion.Free;

        else if (toAllies > RunStart || (_cohesion == Cohesion.RunBack && toAllies > RunStop))
            _cohesion = Cohesion.RunBack;

        // Уже отходим: не останавливаемся на самой границе, иначе будет дёрганье
        else if (_cohesion != Cohesion.Free && toAllies > LeashBack)
            _cohesion = Cohesion.WalkBack;

        // Далеко от своих и враг ближе, чем они: значит, мы оторвались
        else if (toAllies > Leash && toEnemy < toAllies)
            _cohesion = Cohesion.WalkBack;

        else _cohesion = Cohesion.Free;
    }

    private void UpdateMovementFlags(float dt, float distance)
    {
        _faceDirection = Vector3.zero;

        Vector3 toTarget = Flat(TargetAgent.transform.position - transform.position).normalized;

        bool hasAllies = TryGetAlliesCenter(out Vector3 alliesCenter);
        Vector3 toCenter = hasAllies ? Flat(alliesCenter - transform.position) : Vector3.zero;

        UpdateCohesion(hasAllies, toCenter.magnitude, distance);

        if (_cohesion != Cohesion.Free)
        {
            _footwork.Reset();
            _distanceMove = MovementControlFlags.Idle;
            _chasing = false;

            Vector3 back = toCenter.normalized;

            if (_cohesion == Cohesion.RunBack)
            {
                _faceDirection = back;
                MovementControlFlags = MovementControlFlags.RunForward;
                return;
            }

            // Пятимся лицом к врагу, не шагая ему навстречу
            float forward = Vector3.Dot(back, toTarget);
            if (forward > 0f) back -= toTarget * forward;
            MovementControlFlags = ToFlags(back - toTarget * 0.5f, toTarget, false);
            return;
        }

        bool canStrafe = distance <= AwarenessDistance * 2f && !this.InAttackAction();
        _footwork.Tick(dt, _agentCognitiveAbilities, TargetAgent.GuardDirection, canStrafe);

        if (distance > DistanceBetweenTheAgents) _distanceMove = MovementControlFlags.MoveForward;
        else if (distance < MinAttackDistance) _distanceMove = MovementControlFlags.MoveBackward;
        else _distanceMove = MovementControlFlags.Idle;

        Vector3 targetStep = (TargetAgent.Position - Position).normalized;
        if (distance > ChaseStartDistance && Vector3.Dot(TargetAgent.Velocity, targetStep) > 2f) _chasing = true;
        else if (distance <= DistanceBetweenTheAgents) _chasing = false;

        if (_chasing || distance >= RunToTargetDistance) MovementControlFlags = MovementControlFlags.RunForward;
        else if (distance > AwarenessDistance * 2f) MovementControlFlags = ToFlags(MarchDirection(toTarget, toCenter), toTarget, false);
        else MovementControlFlags = _footwork.Strafe | _distanceMove;
    }

    /// <summary> Строй: к цели, подтягиваясь к своим. </summary>
    private static Vector3 MarchDirection(Vector3 toTarget, Vector3 toCenter)
    {
        if (toCenter.magnitude > Leash) return toTarget + toCenter.normalized * 0.7f;
        return toTarget;
    }

    private static Vector3 Flat(Vector3 v) => new(v.x, 0f, v.z);

    private static MovementControlFlags ToFlags(Vector3 direction, Vector3 forward, bool run)
    {
        direction.Normalize();
        float z = Vector3.Dot(direction, forward);
        float x = Vector3.Dot(direction, Vector3.Cross(Vector3.up, forward));
        MovementControlFlags flags = MovementControlFlags.Idle;

        if (z > 0.38f) flags |= run ? MovementControlFlags.RunForward : MovementControlFlags.MoveForward;
        else if (z < -0.38f) flags |= run ? MovementControlFlags.RunBackward : MovementControlFlags.MoveBackward;

        if (x > 0.38f) flags |= run ? MovementControlFlags.RunRight : MovementControlFlags.MoveRight;
        else if (x < -0.38f) flags |= run ? MovementControlFlags.RunLeft : MovementControlFlags.MoveLeft;

        return flags;
    }
}