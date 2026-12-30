using UnityEngine;


// ========
//  ЗАЩИТА
// ========
public partial class Agent 
{
    private enum DefenseDecision
    {
        None,
        BlockCorrect,    // блок в правильную сторону
        BlockWrong,      // перепутал направление
        IgnoreAndAttack, // решил, что успеет ударить первым
        TooLate,         // уже замахнулся/бьёт — блок невозможен
        GaveUp           // поставил блок, но не выдержал и опустил его
    }

    private DefenseDecision _decision = DefenseDecision.None;
    private AttackDirection _observedEnemyDir = AttackDirection.None;
    private float _reactionTimer;
    private bool _readsWindup;
    private float _blockHeldTime;
    private float _blockPatience;
    private float _noThreatTime;

    private bool IsDefending => _decision == DefenseDecision.BlockCorrect || _decision == DefenseDecision.BlockWrong;

    private void UpdateDefense(float dt, float distance)
    {
        AttackDirection enemyDir = TargetAgent.AttackDirection;
        bool threat = enemyDir != AttackDirection.None && distance <= AwarenessDistance;

        // --- Угрозы нет: сбрасываем состояние с небольшой задержкой ---
        if (!threat)
        {
            _noThreatTime += dt;
            if (_noThreatTime >= _blockReleaseDelay) EndDefense();
            return;
        }

        _noThreatTime = 0f;

        // --- Новая атака врага (или повторная после паузы) ---
        if (enemyDir != _observedEnemyDir) BeginObservation(enemyDir);

        bool enemyCommitted = TargetAgent.CurrentActionState == AgentActionStateType.Attack;

        if (_decision == DefenseDecision.None)
        {
            // Не читает замах — «просыпается» только когда удар уже пошёл
            if (!_readsWindup && !enemyCommitted) return;

            _reactionTimer -= dt;
            if (_reactionTimer > 0f) return;

            MakeDecision(enemyDir);
        }
        else if (IsDefending)
        {
            _blockHeldTime += dt;

            // Нетерпеливый агент опускает щит, пока враг ещё в замахе
            if (!enemyCommitted && _blockHeldTime >= _blockPatience)
            {
                UnBlock();
                _decision = DefenseDecision.GaveUp;
                Log("потерял терпение, опустил блок");
            }
        }
    }

    private void BeginObservation(AttackDirection enemyDir)
    {
        _observedEnemyDir = enemyDir;
        _decision = DefenseDecision.None;
        _reactionTimer = RollReactionTime();
        _readsWindup = RollReadsWindup();
        _blockHeldTime = 0f;

        Log($"заметил атаку {enemyDir}: реакция {_reactionTimer:F2}с, читает замах: {_readsWindup}");
    }

    private void MakeDecision(AttackDirection enemyDir)
    {
        // Сам уже в ударе — блок поставить физически нельзя, обмен ударами
        if (this.InAttackAction())
        {
            _decision = DefenseDecision.TooLate;
            Log("решение: слишком поздно (сам в атаке)");
            return;
        }

        if (Random.value < CounterGambleChance)
        {
            _decision = DefenseDecision.IgnoreAndAttack;
            Log("решение: рискнуть и ударить первым");
            return;
        }

        GuardDirection guard = enemyDir.GetRelevantBlockDirectionFromAttackDirection();

        if (Random.value < DirectionMisreadChance)
        {
            guard = RandomOtherGuard(guard);
            _decision = DefenseDecision.BlockWrong;
        }
        else
        {
            _decision = DefenseDecision.BlockCorrect;
        }

        _blockHeldTime = 0f;
        _blockPatience = RollBlockPatience();
        TryGetDirectionToBlock(guard);

        Log($"решение: {_decision}, блок {guard}, терпение {_blockPatience:F2}с");
    }

    private void EndDefense()
    {
        _observedEnemyDir = AttackDirection.None;
        _decision = DefenseDecision.None;
        _reactionTimer = 0f;
        _blockHeldTime = 0f;
        UnBlock(); // внутри уже есть проверка IsBlockOn
    }

    private static GuardDirection RandomOtherGuard(GuardDirection correct)
    {
        GuardDirection result;
        do { result = GuardDirections[Random.Range(0, GuardDirections.Length)]; }
        while (result == correct);
        return result;
    }

    private void TryGetDirectionToBlock(GuardDirection dir)
    {
        _validBlockDirection = dir;

        // Уже в блоке, но смотрит не туда — переключаем
        if (this.InBlockAction() || this.InReboundFromBlockAction())
        {
            if (GuardDirection != dir)
            {
                UnBlock();
                HoldBlock(dir);
            }
        }
        else
        {
            HoldBlock(dir);
        }
    }

    /// <summary> Читает ли агент направление уже по замаху (иначе — только когда удар пошёл). </summary>
    public bool RollReadsWindup() => Random.value < _agentCognitiveAbilities.Perception / 100f;

    /// <summary>
    /// Сколько секунд агент готов держать блок, пока враг ещё в замахе.
    /// Опытные (высокое хладнокровие) держат до конца атаки — Infinity.
    /// </summary>
    public float RollBlockPatience()
    {
        if (_agentCognitiveAbilities.Composure >= 0.7f) return float.PositiveInfinity;
        return Mathf.Lerp(3.2f, 6.2f, _agentCognitiveAbilities.Composure / 0.7f) * Random.Range(0.8f, 1.2f);
    }

    /// <summary>
    /// Время (сек), через которое агент ОТРЕАГИРУЕТ на замечённую угрозу. <br/>
    /// Реакция задаёт среднее, координация — разброс. <br/>
    /// Реальный потолок: длительность Attack-анимации до hit-кадра минус время перехода в Block.
    /// </summary>
    public float RollReactionTime()
    {
        float baseTime = Mathf.Lerp(0.55f, 0.12f, _agentCognitiveAbilities.Reaction / 100f);
        float jitter = Mathf.Lerp(0.30f, 0.08f, _agentCognitiveAbilities.Coordination / 100f);
        return Mathf.Max(0.05f, baseTime * Random.Range(1f - jitter, 1f + jitter));
    }

    /// <summary> Шанс перепутать направление и поставить блок не туда. </summary>
    public float DirectionMisreadChance => Mathf.Lerp(0.20f, 0.02f, _agentCognitiveAbilities.Perception / 100f);

    /// <summary> Шанс решить «успею ударить первым» вместо блока. </summary>
    public float CounterGambleChance => Mathf.Lerp(0.35f, 0.03f, _agentCognitiveAbilities.Composure);


    /// <summary> Меня бьют. Если это не мой текущий враг, значит бьют в спину (или из слепой зоны). </summary>
    private void OnAttackedBy(BaseWarriorAgent attacker)
    {
        if (IsDead || attacker == null || attacker.IsDead || attacker.Team == Team) return;
        if (attacker == TargetAgent || _faceDirection != Vector3.zero || this.InAttackAction()) return;

        if (TargetAgent == null) { TargetAgent = attacker; _hearing.Cancel(); return; }

        Log($"меня бьёт {attacker.name}");
        if (BattleManager.Instance.BattleTime > _targetLockedUntil && Random.value > 0.5f) SwitchTarget(attacker);
    }
}

