using System;
using UnityEngine;
using Random = UnityEngine.Random;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(Animator))]
public partial class Agent : BaseWarriorAgent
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

    private AIAgentTactics _tactics;
    private bool _chasing;
    private const float ChaseStartDistance = 2.5f;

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
    [SerializeField] private Material _teamMaterial;
    private Team _team;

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

    // время удерживания 1 цели, не меняя её
    private float _targetLockedUntil;
    private const float TargetLockTime = 1.5f;

    // плавный поворот к цели (чаще всего новой)
    private float _turnSpeed = 360f;       // град/с
    private float _attackTurnSpeed = 180f;  // во время удара

    // Талант (улучшает реакцию)
    private int _talentBonus = 0;

    public override Team Team => (Team)_team;
    public override void SetTeam(Material teamMaterial)
    {
        _teamMaterial = teamMaterial;
        _team = (Team)_teamMaterial;
    }
    public override Equipment Equipment => _equipment;

    private CognitiveAbilities _agentCognitiveAbilities;
    private RayCast _rayCast;


    protected override void Awake()
    {
        base.Awake();

        Die += OnDie;

        _locomotion = new AgentLocomotion(transform, controller, Animator);
        _footwork = new AgentFootwork();

        _tactics = new AIAgentTactics();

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

        if (BattleManager.Instance.BattleTime < _targetLockedUntil) return;

        // переключаемся, только если новый враг заметно ближе
        if (other < current * 0.7f)
        {
            TargetAgent = agent;
            _targetLockedUntil = BattleManager.Instance.BattleTime + TargetLockTime;
        }
    }

    private static readonly AttackDirection[] AttackDirections = { AttackDirection.Up, AttackDirection.Right, AttackDirection.Down, AttackDirection.Left };
    private static readonly GuardDirection[] GuardDirections = { GuardDirection.Up, GuardDirection.Right, GuardDirection.Down, GuardDirection.Left };

    private AttackDirection _validAttackDirection = AttackDirection.None;
    private GuardDirection _validBlockDirection = GuardDirection.None;



    // ========
    //  OnTick
    // ========
    protected override void OnTick(float dt)
    {
        if (this.IsDead) return;
        base.OnTick(dt);

        AgentGravity.AgentGravityUpdate(dt);
        SelectTarget();
        Movement(dt, out float distance);

        if (TargetAgent == null) return;

        if (TargetAgent.IsDead)
        {
            LoseTarget();
            return;
        }

        UpdateMovementFlags(dt, distance);

        // Повернулся спиной: ни блокировать, ни замахиваться
        if (_faceDirection != Vector3.zero)
        {
            EndDefense();
            if (IsReadyTriggered) CancelAny();
            return;
        }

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
        _chasing = false;
        _faceDirection = Vector3.zero;
    }




    // ==========
    //  ДВИЖЕНИЕ
    // ==========
    private MovementControlFlags _distanceMove = MovementControlFlags.Idle;
    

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
        
        if (controller == null) return;

        Vector3 direction = distance > 0.0001f ? toTarget / distance : transform.forward;
        Vector3 forward = _faceDirection != Vector3.zero ? _faceDirection : direction;

        if (forward.sqrMagnitude > 0.01f)
        {
            float turnSpeed = this.InAttackAction() ? _attackTurnSpeed : _turnSpeed;
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(forward), turnSpeed * dt);
        }

        _locomotion.Tick(dt, MovementControlFlags, forward, gravityY);
    }



    // ==== ЛОГ ====
    
    private void Log(string message)
    {
        if (_debugDefense) Debug.Log($"[{name}] {message}");
    }
}
