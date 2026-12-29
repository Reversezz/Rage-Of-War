using UnityEngine;


// =======
//  АТАКА
// =======
public partial class Agent
{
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

        // Если в плотном строю — выгоднее и практичнее наносить удары сверху или снизу
        if (GetNearbyAgents(radius: 2f).Count >= 5)
        {
            AttackDirection dir = (Random.value < 0.5f) ? AttackDirection.Up : AttackDirection.Down;
            if (!avoidGuard) return dir;
            else
            {
                if (dir.GetRelevantBlockDirectionFromAttackDirection() != enemyGuard) return dir;
                else return (dir == AttackDirection.Up) ? AttackDirection.Down : AttackDirection.Up;
            }
        }
        // Рандомный удар с любой стороны
        else
        {
            int start = Random.Range(0, AttackDirections.Length);
            for (int i = 0; i < AttackDirections.Length; i++)
            {
                AttackDirection dir = AttackDirections[(start + i) % AttackDirections.Length];
                if (!avoidGuard || dir.GetRelevantBlockDirectionFromAttackDirection() != enemyGuard)
                    return dir;
            }
            return AttackDirections[start];
        }        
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
}