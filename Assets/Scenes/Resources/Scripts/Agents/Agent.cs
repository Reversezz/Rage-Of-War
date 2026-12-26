using System;
using UnityEngine;
using Random = UnityEngine.Random;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(Animator))]
public class Agent : BaseWarriorAgent
{
    [Header("Компоненты")]
    public CharacterController controller;

    [Header("Цель")]
    public BaseWarriorAgent TargetAgent;

    [Header("Настройки Агента")]
    public float MoveSpeed = 1.5f;
    public float SprintSpeed = 4f;
    public float JumpHeight = 1.5f;
    public float SpeedChangeRate = 10f;
    public float AnimSmoothTime = 0.12f;

    private AgentLocomotion _locomotion;
    private AgentFootwork _footwork;

    [Header("Волосы")]
    public Transform Hair;
    public Transform Beard;

    [Header("Настройки ИИ")]
    [Tooltip("Расстояние между агентами в стычке")]
    public float DistanceBetweenTheAgents = 1.66f;
    [Tooltip("Радиус, в котором агент замахивается (Ready)")]
    public float AwarenessDistance = 2.52f;
    [Tooltip("Радиус, в котором агент точно достанет до врага (Attack)")]
    public float MinAttackDistance = 1.58f;

    [Header("Реакция и защита")]
    
    [Tooltip("Сколько секунд угрозы нет, прежде чем опустить блок. Защита от «моргания» состояний аниматора")]
    [SerializeField] private float _blockReleaseDelay = 0.12f;
    [SerializeField] private bool _debugDefense;

    [Header("Команда")]
    [SerializeField] private Material _team;

    [Header("Снаряжение")]
    [SerializeField] private Equipment _equipment;

    [Header("Слух")]
    [Tooltip("В стычке реагируем на бой другого врага, только если он ближе этого расстояния")]
    [SerializeField] private float _investigateStopDistance = 2.5f;
    [SerializeField] private float _hearingTurnSpeed = 6f;
    private AgentHearing _hearing;

    [Header("Поиск цели")]
    [Tooltip("Доля от MoveSpeed, с которой агент бродит, пока у него нет цели")]
    private AgentSearch _search;

    private float _targetLockedUntil;
    private const float TargetLockTime = 1.5f;

    private float _turnSpeed = 360f;       // град/с
    private float _attackTurnSpeed = 90f;  // во время удара

    // Талант (улучшает реакцию)
    private int _talentBonus = 0;

    public override Team Team => (Team)_team;
    public override void SetTeam(Material teamMaterial) => _team = teamMaterial;
    public override Equipment Equipment => _equipment;

    private CognitiveAbilities _agentCognitiveAbilities;
    private RayCast _rayCast;


    protected override void Awake()
    {
        base.Awake();

        Die += OnDie;

        _locomotion = new AgentLocomotion(transform, controller, Animator);
        _footwork = new AgentFootwork();

        _hearing = new AgentHearing();
        _search = new AgentSearch(() => GetEnemyCount > 0);

        // Характеристики нужно создавать явно: до этого свойство было нулевой структурой
        _talentBonus = Random.Range(0, 80);
        _agentCognitiveAbilities = new CognitiveAbilities(_talentBonus);
        _attackCooldown = RollAttackCooldown();

        _rayCast = GetComponent<RayCast>();
        _rayCast.OnRaycastHit += Agent_OnRaycastHit;
    }

    protected override void OnDie()
    {
        Debug.Log($"{name}: попал в OnDie() в Agent");

        LoseTarget();
        base.OnDie();
    }

    protected override void OnEnable()
    {
        base.OnEnable();

        SoundLibrary.SoundWasPlayed += OnSoundHeard;
        AttackedBy += OnAttackedBy;
    }

    protected override void OnDisable()
    {
        base.OnDisable();

        SoundLibrary.SoundWasPlayed -= OnSoundHeard;
        AttackedBy -= OnAttackedBy;

        if (_rayCast != null) _rayCast.OnRaycastHit -= Agent_OnRaycastHit;
    }

    // При попадании луча во что-либо. Если агент что-то увидел
    private void Agent_OnRaycastHit(RaycastHit obj)
    {
        if (!obj.transform.root.TryGetComponent(out BaseWarriorAgent agent)) return;
        if (agent == this || agent.IsDead || this.Team == agent.Team) return;
        if (this.InAttackAction()) return;

        if (TargetAgent == null)
        {
            TargetAgent = agent;
            return;
        }

        // Новый враг ближе — переключаемся (sqrMagnitude дешевле magnitude)
        float current = (TargetAgent.Position - Position).sqrMagnitude;
        float other = (agent.Position - Position).sqrMagnitude;

        if (Time.time < _targetLockedUntil) return;

        // переключаемся, только если новый враг заметно ближе
        if (other < current * 0.7f)
        {
            TargetAgent = agent;
            _targetLockedUntil = Time.time + TargetLockTime;
        }
    }

    private static readonly AttackDirection[] AttackDirections = { AttackDirection.Up, AttackDirection.Right, AttackDirection.Down, AttackDirection.Left };
    private static readonly GuardDirection[] GuardDirections = { GuardDirection.Up, GuardDirection.Right, GuardDirection.Down, GuardDirection.Left };

    private AttackDirection _validAttackDirection = AttackDirection.None;
    private GuardDirection _validBlockDirection = GuardDirection.None;

    protected override void OnTick(float dt)
    {
        if (this.IsDead) return;
        base.OnTick(dt);

        AgentGravity.AgentGravityUpdate(dt);

        Movement(dt, out float distance);

        if (TargetAgent == null) return;

        if (TargetAgent.IsDead)
        {
            LoseTarget();
            return;
        }

        UpdateMovementFlags(dt, distance);
        UpdateDefense(dt, distance);
        UpdateOffense(dt, distance);
    }

    private void LoseTarget()
    {
        TargetAgent = null;
        EndDefense();                           // опустить блок, сбросить решения защиты
        StartAttackCooldown();
        if (IsReadyTriggered) CancelAny();  // не стоять вечно в замахе (или добавить в аниматор триггер отмены замаха)
        MovementControlFlags = MovementControlFlags.Idle;
        _footwork?.Reset();
    }





    // ==========
    //  ДВИЖЕНИЕ
    // ==========
    private MovementControlFlags _distanceMove = MovementControlFlags.Idle;

    private void UpdateMovementFlags(float dt, float distance)
    {
        // Кружить можно только в стычке и пока сами не в ударе
        bool canStrafe = distance <= AwarenessDistance && !this.InAttackAction();
        _footwork.Tick(dt, _agentCognitiveAbilities, TargetAgent.GuardDirection, canStrafe);

        // Боковой шаг + подход/отход по дистанции = диагональ. Флаги пересобираются каждый тик
        MovementControlFlags flags = _footwork.Strafe;

        if (distance > DistanceBetweenTheAgents) _distanceMove = MovementControlFlags.MoveForward;
        else if (distance < MinAttackDistance) _distanceMove = MovementControlFlags.MoveBackward;
        else if (_distanceMove == MovementControlFlags.MoveForward && distance <= DistanceBetweenTheAgents
              || _distanceMove == MovementControlFlags.MoveBackward && distance >= MinAttackDistance)
            _distanceMove = MovementControlFlags.Idle;

        if (distance >= 7f) flags = MovementControlFlags.RunForward;
        else flags |= _distanceMove;

        MovementControlFlags = flags;
    }

    protected override void Movement(float dt, out float distance)
    {
        // Синхронизируем настройки, чтобы правка в инспекторе работала в Play
        _locomotion.MoveSpeed = MoveSpeed;
        _locomotion.SprintSpeed = SprintSpeed;
        _locomotion.SmoothTime = AnimSmoothTime;

        float gravityY = AgentGravity.AgentVelocity.y;

        if (TargetAgent == null)
        {
            distance = 0f;
            Investigate(dt, gravityY);
            return;
        }

        _hearing.Cancel();
        _search.Reset();

        Vector3 toTarget = TargetAgent.transform.position - transform.position;
        toTarget.y = 0f;
        distance = toTarget.magnitude;

        Vector3 direction = distance > 0.0001f ? toTarget / distance : transform.forward;

        if (toTarget.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(toTarget);
            //transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, dt * 16f);

            float turnSpeed = this.InAttackAction() ? _attackTurnSpeed : _turnSpeed;
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, turnSpeed * dt);
        }

        _locomotion.Tick(dt, MovementControlFlags, direction, gravityY);
    }





    // ======
    //  СЛУХ
    // ======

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
        _targetLockedUntil = Time.time + TargetLockTime;
    }

    /// <summary> Нет цели. Приоритет: звук → осмотр местности → стоим (врагов не осталось). </summary>
    private void Investigate(float dt, float gravityY)
    {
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






    // ========
    //  ЗАЩИТА
    // ========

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
        if (attacker == TargetAgent) return;
        if (this.InAttackAction()) return;

        if (TargetAgent == null) { TargetAgent = attacker; _hearing.Cancel(); return; }

        Log($"меня бьёт {attacker.name}");
        if (Time.time > _targetLockedUntil && Random.value > 0.5f) SwitchTarget(attacker);
    }





    // =======
    //  АТАКА
    // =======

    private enum AttackDecision
    {
        Cooldown,   // «выдыхает»: после удара или блока новых замахов нет
        Evaluating, // кд прошёл, ждёт удобного момента
        Windup      // замах начат, ждёт дистанции для удара
                    // сюда позже: WindupChange (смена направления в замахе), GaveUp (снять замах ради блока)
    }

    private AttackDecision _attackDecision = AttackDecision.Cooldown;
    private float _attackCooldown;      // сколько ещё выдерживать паузу
    private float _evaluateTime;        // сколько уже ждёт удобного момента
    private float _maxWaitForOpening;   // потом ударит и без «окна»

    private bool IsAttackBusy => this.InReadyAttackAction() || this.InAttackAction() || this.InReboundFromAttackAction();

    private void UpdateOffense(float dt, float distance)
    {
        // Защищается — замах уже сброшен в HoldBlock. После блока: короткая пауза, потом оценка момента
        if (IsDefending)
        {
            if (_attackDecision != AttackDecision.Cooldown) StartAttackCooldown(0.3f);
            return;
        }

        // «Успею ударить первым» — идёт мимо кд и мимо оценки момента
        bool rushed = _decision == DefenseDecision.IgnoreAndAttack;
        if (rushed && _attackDecision != AttackDecision.Windup && !IsAttackBusy && distance <= AwarenessDistance)
        {
            if (TryGetDirectionToReadyAttack(ChooseAttackDirection()))
                _attackDecision = AttackDecision.Windup;
        }

        switch (_attackDecision)
        {
            case AttackDecision.Cooldown:
                // Кд тикает только когда агент не в замахе, ударе или отскоке
                if (!IsAttackBusy) _attackCooldown -= dt;
                if (_attackCooldown <= 0f) BeginEvaluating();
                break;

            case AttackDecision.Evaluating:
                {
                    _evaluateTime += dt;
                    if (distance > AwarenessDistance || IsAttackBusy) break;

                    AgentActionStateType enemy = TargetAgent.CurrentActionState;

                    bool enemyAttacking = enemy == AgentActionStateType.Windup || enemy == AgentActionStateType.Attack;

                    bool opening = enemy == AgentActionStateType.Inactive
                                || enemy == AgentActionStateType.ReboundAttack  // его удар отбит — лучший момент для контратаки
                                || enemy == AgentActionStateType.ReboundBlock;

                    // Враг атакует — это дело защиты. Враг в блоке — ждём, пока не кончится терпение
                    if (!enemyAttacking && (opening || _evaluateTime >= _maxWaitForOpening))
                    {
                        if (TryGetDirectionToReadyAttack(ChooseAttackDirection()))
                        {
                            _attackDecision = AttackDecision.Windup;
                            Log($"атака: замах {_validAttackDirection} (ждал {_evaluateTime:F2}с)");
                        }
                    }
                    break;
                }

            case AttackDecision.Windup:
                if (!IsReadyTriggered)
                {
                    // Замах сорван (блок или отскок)
                    StartAttackCooldown();
                    break;
                }

                if (this.InReadyAttackAction() && (rushed || distance <= DistanceBetweenTheAgents))
                {
                    ReleaseAttack();
                    StartAttackCooldown();
                }
                break;
        }
    }

    private void BeginEvaluating()
    {
        _attackDecision = AttackDecision.Evaluating;
        _evaluateTime = 0f;
        _maxWaitForOpening = RollMaxWaitForOpening();
    }

    private void StartAttackCooldown(float scale = 1f)
    {
        _attackDecision = AttackDecision.Cooldown;
        _attackCooldown = RollAttackCooldown() * scale;
    }

    /// <summary> Умный агент не бьёт туда, где у врага стоит блок (шанс зависит от восприятия). </summary>
    private AttackDirection ChooseAttackDirection()
    {
        GuardDirection enemyGuard = TargetAgent.GuardDirection;

        bool avoidGuard = enemyGuard != GuardDirection.None && Random.value < _agentCognitiveAbilities.Perception / 100f;

        int start = Random.Range(0, AttackDirections.Length);
        for (int i = 0; i < AttackDirections.Length; i++)
        {
            AttackDirection dir = AttackDirections[(start + i) % AttackDirections.Length];
            if (!avoidGuard || dir.GetRelevantBlockDirectionFromAttackDirection() != enemyGuard)
                return dir;
        }
        return AttackDirections[start];
    }

    /// <summary> Пауза между атаками: хладнокровный выбирает момент дольше, торопыга бьёт чаще. </summary>
    private float RollAttackCooldown() => Mathf.Lerp(0.4f, 1.6f, _agentCognitiveAbilities.Composure) * Random.Range(0.7f, 1.3f);

    /// <summary> Сколько агент готов ждать «окна», прежде чем ударить без него. </summary>
    private float RollMaxWaitForOpening() => Mathf.Lerp(0.6f, 2.5f, _agentCognitiveAbilities.Composure) * Random.Range(0.8f, 1.2f);

    /// <summary>
    /// Возвращает true, только если замах реально начался (иначе AttackDecision не меняем).
    /// Защита от багов: новый триггер при уже нажатом, повторный замах, уже выбранная директория.
    /// </summary>
    private bool TryGetDirectionToReadyAttack(AttackDirection direction)
    {
        if (IsReadyTriggered) return false;
        if (CurrentActionState == AgentActionStateType.Windup) return false;
        if (AttackDirection != AttackDirection.None) return false;

        _validAttackDirection = direction;
        ReadyAttack(direction);
        return IsReadyTriggered; // ReadyAttack ставит флаг, только если триггер валиден
    }







    // ==== ЛОГ ====
    
    private void Log(string message)
    {
        if (_debugDefense) Debug.Log($"[{name}] {message}");
    }
}
