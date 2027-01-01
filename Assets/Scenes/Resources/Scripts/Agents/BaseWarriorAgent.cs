using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


public abstract class BaseWarriorAgent : BaseAgent
{
    protected virtual void OnDie()
    {
        Debug.Log($"{name}: попал в OnDie() в BaseWarriorAgent");

        if (CurrentAnimName != string.Empty)  CurrentAnimName = string.Empty;
        if (IsReadyTriggered != false)        IsReadyTriggered = false;
        if (IsBlockOn != false)               IsBlockOn = false;
        if (triggerReadyName != null)         triggerReadyName = null;

        // Отключаем коллайдер агента
        if (TryGetComponent(out CharacterController cc)) cc.enabled = false;
    }

    private void OnDead()
    {
        // Отключаем зрение агента (на игроке не сработает, потому что на нём нет RayCast)
        if (TryGetComponent(out RayCast r)) r.enabled = false;

        // Отключение коллайдеров оружия и щита агента
        SetColliderEnabled(Equipment.Weapon, value: false);
        SetColliderEnabled(Equipment.Shield, value: false);

        //if (TryGetComponent(out Animator a)) a.enabled = false;

        void SetColliderEnabled(Weapon weapon, bool value)
        {
            if (weapon != null && weapon.TryGetComponent(out Collider collider))
            {
                collider.enabled = value;
            }
        }
    }


    private readonly string[] ReadyTriggers = { "ReadyAttackUP", "ReadyAttackRIGHT", "ReadyAttackDOWN", "ReadyAttackLEFT" };
    private readonly string[] AttackTriggers = { "AttackUP", "AttackRIGHT", "AttackDOWN", "AttackLEFT" };
    private readonly string[] BlockTriggers = { "BlockUP", "BlockRIGHT", "BlockDOWN", "BlockLEFT", "UnBlock" };
    private readonly string[] ReboundAttackTriggers = { "ReboundAttackUP", "ReboundAttackRIGHT", "ReboundAttackLEFT", "ReboundAttackDOWN" };
    private readonly string[] BlockReboundTriggers = { "BlockUpRebound", "BlockRightRebound", "BlockLeftRebound", "BlockDownRebound" };
    private readonly string[] ImpactTriggers = { "BlowImpactUP", "BlowImpactUPfromBack", "BlowImpactDOWN", "BlowImpactDOWNfromBack", "BlowImpactRIGHT", "BlowImpactLEFT" };


    public abstract Team Team { get; }

    /// <summary> Назначает команду агенту (вызывается при спавне). </summary>
    public abstract void SetTeam(Material teamMaterial);

    public abstract Equipment Equipment { get; }


    // - - -  ПОБЕДА (команда агента осталась последней) - - - 
    public event Action MyTeamWon;

    public List<BaseWarriorAgent> GetAllyAgents => GetActiveAgents.Select(agent => (BaseWarriorAgent)agent)
                                                     .Where(agent => this.Team == agent.Team).ToList();

    public List<BaseWarriorAgent> GetEnemyAgents => GetActiveAgents.Select(agent => (BaseWarriorAgent)agent)
                                                     .Where(agent => this.Team != agent.Team).ToList();


    public List<BaseWarriorAgent> GetNearbyAgents(float radius) => GetNearbyAgents(Position, radius);

    public List<BaseWarriorAgent> GetNearbyAgents(Vector3 point, float radius)
    {
        List<BaseWarriorAgent> result = new();

        foreach (BaseAgent baseAgent in GetActiveAgents)
        {
            var agent = (BaseWarriorAgent)baseAgent;
            if ((agent.Position - point).sqrMagnitude <= radius * radius) result.Add(agent);
        }

        return result;
    }


    public int GetAlliesCount => CountActive(allies: true);
    public int GetEnemyCount => CountActive(allies: false);

    private int CountActive(bool allies)
    {
        Team myTeam = Team;
        int count = 0;

        foreach (BaseAgent agent in GetActiveAgents)
            if ((((BaseWarriorAgent)agent).Team == myTeam) == allies)
                count++;

        return count;
    }


    /// <summary> Если агент — игрок </summary>
    public bool IsPlayer
    {
        get
        {
            if (this.TryGetComponent(out PlayerAgent player))
            {
                if (player.AgentState == AgentState.Active)
                    return true;
            }
            return false;
        }
    }

    /// <summary> Если агент — бот </summary>
    public bool IsAI
    {
        get
        {
            if (this.TryGetComponent(out Agent ai))
            {
                if (ai.AgentState == AgentState.Active)
                    return true;
            }
            return false;
        }
    }


    public static explicit operator BaseWarriorAgent(Transform AgentRoot)
    {
        if (AgentRoot.TryGetComponent(out BaseWarriorAgent agent)) 
            return agent;
        
        throw new MissingComponentException($"Не удалось найти компонент агента у {AgentRoot.name} в explicit operator BaseWarriorAgent()");
    }

    public MovementControlFlags MovementControlFlags { get; set; }

    public AgentActionStateType CurrentActionState
    {
        get
        {
            bool readyAction = CurrentAnimName.Contains("READY");
            bool attackAction = CurrentAnimName.Contains("ATTACK") && !CurrentAnimName.Contains("REBOUND");
            bool blockAction = CurrentAnimName.Contains("BLOCK") && !CurrentAnimName.Contains("REBOUND");
            bool reboundAttackAction = CurrentAnimName.Contains("REBOUND_ATTACK");
            bool reboundBlockAction = CurrentAnimName.Contains("BLOCK") && CurrentAnimName.Contains("REBOUND");

            if (readyAction)              return AgentActionStateType.Windup;
            else if (attackAction)        return AgentActionStateType.Attack;
            else if (blockAction)         return AgentActionStateType.Block;
            else if (reboundAttackAction) return AgentActionStateType.ReboundAttack;
            else if (reboundBlockAction)  return AgentActionStateType.ReboundBlock;
            else                          return AgentActionStateType.Inactive;
        }
    }

    public AttackDirection AttackDirection
    {
        get
        {
            if (CurrentActionState is AgentActionStateType.Windup or AgentActionStateType.Attack)
            {
                if (CurrentAnimName.Contains("UP"))         return AttackDirection.Up;
                else if (CurrentAnimName.Contains("DOWN"))  return AttackDirection.Down;
                else if (CurrentAnimName.Contains("LEFT"))  return AttackDirection.Left;
                else if (CurrentAnimName.Contains("RIGHT")) return AttackDirection.Right;

                else return AttackDirection.None;
            }
            else return AttackDirection.None;
        }
    }

    public GuardDirection GuardDirection
    {
        get
        {
            if (CurrentActionState is AgentActionStateType.Block or AgentActionStateType.ReboundBlock)
            {
                if (CurrentAnimName.Contains("UP"))         return GuardDirection.Up;
                else if (CurrentAnimName.Contains("DOWN"))  return GuardDirection.Down;
                else if (CurrentAnimName.Contains("LEFT"))  return GuardDirection.Left;
                else if (CurrentAnimName.Contains("RIGHT")) return GuardDirection.Right;

                else return GuardDirection.None;
            }
            else return GuardDirection.None;
        }
    }

    // Рабочие поля
    public Vector3 Position;
    public float Speed
    {
        get
        {
            Vector3 v = _characterController.velocity;
            return new Vector3(v.x, 0f, v.z).magnitude;
        }        
    }
    public Vector3 Velocity => _characterController.velocity;

    public int AgentHeight => TryGetComponent(out AgentAppearance a) ? a.ResultHeight : 0;

    private bool IsWon = false;

    // Флаг, чтобы агент знали, можно ли начинать новый замах
    protected bool IsReadyTriggered = false;

    private CharacterController _characterController;
    private Equipment BW_Equipment;
    private bool _isGotEquipmentComponent;

    // Для звука относительно него
    private PlayerAgent player;

    protected override void Awake()
    {
        base.Awake();
        Dead += OnDead;

        Animator = GetComponent<Animator>();
        _characterController = GetComponent<CharacterController>();
        _isGotEquipmentComponent = TryGetComponent(out BW_Equipment);
    }

    protected virtual void Start()
    {
        if (_isGotEquipmentComponent)
        {
            if (BW_Equipment.Weapon != null)
            {
                BW_Equipment.Weapon.OnWeaponHit += Weapon_OnWeaponHit;
                BW_Equipment.Weapon.OnBodyHit += Agent_OnBodyHit;
                BW_Equipment.Weapon.OnObstacleHit += Weapon_OnObstacleHit;
            }
            else throw new Exception($"У агента {BW_Equipment.transform.root.name}: Weapon == null");

            if (BW_Equipment.Shield != null) BW_Equipment.Shield.OnShieldBlocked += Shield_OnShieldBlocked;
            else throw new Exception($"У агента {BW_Equipment.transform.root.name}: Shield == null");
        }

        FixedHP = Health;

        player = FindAnyObjectByType<PlayerAgent>();
    }

    protected string CurrentAnimName = string.Empty;
    private int FixedHP;
    protected override void OnTick(float dt)
    {
        base.OnTick(dt);

        Position = transform.position;
        CurrentAnimName = Animator.GetCurrentAnimationName(1);

        if (Health != FixedHP)
        {
            HealthChanged?.Invoke(Health);
            FixedHP = Health;
        }

        if (!IsWon && GetEnemyCount == 0)
        {
            IsWon = true;
            MyTeamWon?.Invoke();
        }
    }

    

    // --- ОБРАБОТЧИКИ СОБЫТИЙ ОРУЖИЯ ---

    /// <summary> Срабатывает при изменении количества ХП у агента. </summary>
    public event Action<float> HealthChanged;

    /// <summary> Агента ударили (или он принял удар на щит). Аргумент: кто бьёт. </summary>
    public event Action<BaseWarriorAgent> AttackedBy;


    private void Weapon_OnWeaponHit(AttackCollisionData attackCollisionData, bool IsNoValidBlockDamage)
    {
        if (attackCollisionData.Victim != null)
        {
            var victim = attackCollisionData.Victim;

            // Дружеский урон выключен: удар по своему не наносит урона
            if (!GameSettings.Current.FriendlyDamage && victim.Team == Team) return;

            float damage = !IsNoValidBlockDamage ? attackCollisionData.DamageInfo.WeaponDamage 
                                                 : attackCollisionData.DamageInfo.WeaponDamage * 0.25f;

            // Обработка удара
            victim.Health -= (int)damage;
            victim.AttackedBy?.Invoke(attackCollisionData.Attacker);

            // Обработка звука удара
            victim.PlaySound(SoundLibrary.GetRandom(SoundLibrary.SwordSlash), this.GetSoundVolumeFromDistance(player, SoundLibrary.SoundType.SwordSlash));
            SoundLibrary.Emit(SoundLibrary.SoundType.SwordSlash, attackCollisionData.Attacker);
        }
    }

    private void Weapon_OnObstacleHit(Collider collider)
    {
        if (collider.transform.root != null) Debug.Log($"Удар по препятствию: {collider.name}");
    }


    // --- ДЕЙСТВИЯ (ОБЕРТКИ ДЛЯ ТРИГГЕРОВ) ---

    private bool IsBlockOn;
    /// <summary> Блокирует ли сейчас агент </summary>
    protected bool IsBlocking => IsBlockOn;

    public bool CanStartBlock
    {
        get
        {
            if (!this.InAttackAction()) return true;

            // в переходе current ещё READY, его прогресс не считается
            return !Animator.IsInTransition(1) && Animator.GetAnimationStateProgress(1) >= 0.8f;
        }
    }

    public void HoldBlock(GuardDirection direction)
    {
        if (!IsBlockOn)
        {
            string triggerName = direction switch
            {
                GuardDirection.Up => "BlockUP",
                GuardDirection.Right => "BlockRIGHT",
                GuardDirection.Down => "BlockDOWN",
                GuardDirection.Left => "BlockLEFT",
                _ => null
            };
            if (triggerName == null) return;

            // чистим очередь
            foreach (var t in ReadyTriggers) Animator.ResetTrigger(t);
            foreach (var t in AttackTriggers) Animator.ResetTrigger(t);
            foreach (var t in BlockTriggers) Animator.ResetTrigger(t);

            IsReadyTriggered = false;
            triggerReadyName = null;

            Animator.SetTrigger(triggerName);
            IsBlockOn = true;
        }
    }

    private void Shield_OnShieldBlocked()
    {
        string reboundTrigger = GuardDirection switch
        {
            GuardDirection.Up => "BlockUpRebound",
            GuardDirection.Right => "BlockRightRebound",
            GuardDirection.Down => "BlockDownRebound",
            GuardDirection.Left => "BlockLeftRebound",
            _ => null
        };

        if (reboundTrigger != null)
        {
            Animator.SetTrigger(reboundTrigger);
            this.PlaySound(SoundLibrary.GetRandom(SoundLibrary.ShieldBlocks), this.GetSoundVolumeFromDistance(player, SoundLibrary.SoundType.ShieldBlock));
            SoundLibrary.Emit(SoundLibrary.SoundType.ShieldBlock, this);
        }
    }
        
    public void UnBlock() 
    {
        if (IsBlockOn)
        {
            Animator.SetTrigger("UnBlock");
            IsBlockOn = false;
        }            
    }

    private string triggerReadyName = null;
    public void ReadyAttack(AttackDirection direction)
    {
        if (BattleManager.Instance.BattleTime < _stunnedUntil) return;

        // чистим очередь
        foreach (var t in ReadyTriggers) Animator.ResetTrigger(t);
        foreach (var t in AttackTriggers) Animator.ResetTrigger(t);
        foreach (var t in BlockTriggers) Animator.ResetTrigger(t);        

        triggerReadyName = direction switch
        {
            AttackDirection.Up => "ReadyAttackUP",
            AttackDirection.Right => "ReadyAttackRIGHT",
            AttackDirection.Down => "ReadyAttackDOWN",
            AttackDirection.Left => "ReadyAttackLEFT",
            _ => null
        };

        if (triggerReadyName != null)
        {
            IsBlockOn = false;
            Animator.SetTrigger(triggerReadyName);
            IsReadyTriggered = true;
        }
    }

    public void ReleaseAttack()
    {
        if (triggerReadyName == null) return; // Если замаха не было — выходим

        string triggerAttackName = triggerReadyName switch
        {
            "ReadyAttackUP" => "AttackUP",
            "ReadyAttackRIGHT" => "AttackRIGHT",
            "ReadyAttackDOWN" => "AttackDOWN",
            "ReadyAttackLEFT" => "AttackLEFT",
            _ => null
        };

        if (triggerAttackName != null)
        {
            Animator.SetTrigger(triggerAttackName);
        }

        triggerReadyName = null; // Очищаем
        IsReadyTriggered = false;
    }


    // --- АНИМАЦИОННЫЕ ИВЕНТЫ ---

    public void OnAttackStartSwing()
    {
        if (IsDead) return;

        Equipment.Weapon.StartSwing();
    }

    public void OnAttackHitFrame()
    {
        if (IsDead) return;

        if (Equipment.Weapon.CheckHit() != SwingHitResult.None)
        {
            string reboundTrigger = AttackDirection switch
            {
                AttackDirection.Up => "ReboundAttackUP",
                AttackDirection.Right => "ReboundAttackRIGHT",
                AttackDirection.Down => "ReboundAttackDOWN",
                AttackDirection.Left => "ReboundAttackLEFT",
                _ => null
            };

            if (reboundTrigger != null)
            {
                Animator.SetTrigger(reboundTrigger);
                IsReadyTriggered = false;
                triggerReadyName = null; // Очищаем при отскоке
            }
        }
    }

    private const float HitStunTime = 0.15f;
    private float _stunnedUntil;

    private void Agent_OnBodyHit(Weapon attackerWeapon)
    {
        if (IsDead) return;
                
        var attacker = (BaseWarriorAgent)attackerWeapon.transform.root;

        // Чтоб союзники не дёргались
        if (!GameSettings.Current.FriendlyDamage && attacker.Team == Team) return;

        Vector3 local = this.transform.InverseTransformDirection(attacker.transform.position - this.transform.position);
        float angle = Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg; // 0 спереди, +90 справа
        AttackDirection dir = attacker.AttackDirection;

        string trigger;

        // враг спереди
        if (Mathf.Abs(angle) <= 45f) 
            trigger = Pick(dir, "BlowImpactUP", "BlowImpactDOWN", "BlowImpactRIGHT", "BlowImpactLEFT");

        // враг сзади
        else if (Mathf.Abs(angle) >= 135f) 
            trigger = Pick(dir, "BlowImpactUPfromBack", "BlowImpactDOWNfromBack", "BlowImpactLEFT", "BlowImpactRIGHT");

        // враг справа
        else if (angle > 0f) trigger = Pick(dir, "BlowImpactLEFT", "BlowImpactLEFT", "BlowImpactDOWN", "BlowImpactUPfromBack");

        // враг слева
        else trigger = Pick(dir, "BlowImpactRIGHT", "BlowImpactRIGHT", "BlowImpactUPfromBack", "BlowImpactDOWN");
        
        // Эффект стана
        _stunnedUntil = BattleManager.Instance.BattleTime + HitStunTime;
        CancelAny(); // если ударили — не может продолжать атаку например

        Animator.SetTrigger(trigger);
    }

    private string Pick(AttackDirection direction, string up, string down, string right, string left) => direction switch    
    {
        AttackDirection.Up => up,
        AttackDirection.Down => down,
        AttackDirection.Right => right,
        AttackDirection.Left => left,
        _ => null
    };

    public void CancelAny()
    {
        if (triggerReadyName == null) return;

        foreach (var t in ReadyTriggers) Animator.ResetTrigger(t);
        foreach (var t in AttackTriggers) Animator.ResetTrigger(t);
        foreach (var t in BlockTriggers) Animator.ResetTrigger(t);

        Animator.SetTrigger("CancelAny");

        triggerReadyName = null;
        IsBlockOn = false;
        IsReadyTriggered = false;
    }
}   