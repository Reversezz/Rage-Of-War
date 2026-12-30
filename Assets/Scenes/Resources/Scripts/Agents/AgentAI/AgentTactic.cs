using System.Collections.Generic;
using UnityEngine;

/// <summary> Выбор цели и боевое движение. </summary>
public partial class Agent
{
    private const float TargetSearchRadius = 10f;
    private const int MaxAttackersPerTarget = 4;
    private const float CloseCombat = 2.5f;

    private Vector3 _faceDirection; // zero — смотрим на цель
    private float _nextTargetSearch;

    private void SelectTarget()
    {
        if (BattleManager.Instance.BattleTime < _nextTargetSearch) return;
        _nextTargetSearch = BattleManager.Instance.BattleTime + 0.5f;
        if (TargetAgent != null && (this.InAttackAction() || BattleManager.Instance.BattleTime < _targetLockedUntil) && _faceDirection != Vector3.zero) return;

        BaseWarriorAgent best = null;
        float bestScore = float.MaxValue;
        float currentScore = float.MaxValue;

        foreach (BaseAgent agent in AllAgents)
        {
            var enemy = (BaseWarriorAgent)agent;
            if (!enemy.IsAlive || enemy.Team == Team) continue;

            float distance = Vector3.Distance(transform.position, enemy.transform.position);
            if (distance > TargetSearchRadius) continue;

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

    private void UpdateMovementFlags(float dt, float distance)
    {
        _tactics.Tick(this, _agentCognitiveAbilities.Composure);
        _faceDirection = Vector3.zero;

        Vector3 toTarget = Flat(TargetAgent.transform.position - transform.position).normalized;

        if (_tactics.Stance == TacticStance.Retreat)
        {
            _footwork.Reset();
            _distanceMove = MovementControlFlags.Idle;
            _chasing = false;

            Vector3 toRally = Flat(_tactics.RallyPoint - transform.position);

            // Далеко бежать и враг не вплотную: разворачиваемся и бежим лицом к своим
            if (toRally.magnitude > 5f)
            {
                SwitchTargetInRadius(_tactics.RallyPoint, radius: 5f);
                _faceDirection = toRally.normalized;
                MovementControlFlags = MovementControlFlags.RunForward;
                return;
            }

            // Иначе пятимся лицом к врагу, не шагая ему навстречу
            Vector3 away = toRally.normalized;
            float forward = Vector3.Dot(away, toTarget);
            if (forward > 0f) away -= toTarget * forward;
            MovementControlFlags = ToFlags(away - toTarget * 0.5f, toTarget, false);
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

        if (_chasing || distance >= TargetSearchRadius + 3f) MovementControlFlags = MovementControlFlags.RunForward;
        else if (distance > AwarenessDistance * 2f) MovementControlFlags = ToFlags(MarchDirection(toTarget), toTarget, false);
        else MovementControlFlags = _footwork.Strafe | _distanceMove;
    }

    /// <summary> Строй: к цели, не отрываясь от группы и не толкаясь. </summary>
    private Vector3 MarchDirection(Vector3 toTarget)
    {
        Vector3 direction = toTarget;
        Squad squad = _tactics.Squad;
        if (squad == null) return direction;

        Vector3 toCenter = Flat(squad.Center - transform.position);
        if (toCenter.magnitude > 4f) direction += toCenter.normalized * 0.7f;

        //direction += Vector3.ClampMagnitude(toCenter / 8f, 0.7f);

        return direction;
    }

    private void SwitchTargetInRadius(Vector3 point, float radius)
    {
        // цель уже возле точки сбора, не меняем
        if ((TargetAgent.Position - point).sqrMagnitude <= radius * radius) return;

        List<BaseWarriorAgent> enemies = GetNearbyAgents(point, radius);
        enemies.RemoveAll(a => a.Team == Team);

        if (enemies.Count > 0) SwitchTarget(enemies[Random.Range(0, enemies.Count)]);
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