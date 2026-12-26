using System.Collections.Generic;
using UnityEngine;

public enum TacticStance { Fight, Retreat }

/// <summary> Союзники, стоящие цепочкой рядом друг с другом. Решение отходить принимается на всю группу. </summary>
public sealed class Squad
{
    public readonly List<BaseWarriorAgent> Members = new();
    public Team Team;
    public Vector3 Center;
    public Squad Rally; // куда отходить; null — дерёмся
}

public static class SquadSystem
{
    private const float LinkRadius = 4f;     // ближе этого — одна группа
    private const float EnemyRadius = 9f;
    private const float RallyRadius = 15f;
    private const int MinRallySize = 6;      // отходим только к группе больше 5
    private const int LowHealth = 60;
    private const float Interval = 0.5f;

    private static readonly List<Squad> _squads = new();
    private static readonly Dictionary<BaseWarriorAgent, Squad> _byAgent = new();
    private static float _nextUpdate;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reset()
    {
        _squads.Clear();
        _byAgent.Clear();
        _nextUpdate = 0f;
    }

    public static Squad Get(BaseWarriorAgent agent)
    {
        float now = BattleManager.Instance.BattleTime;
        // второе условие: на новой сцене часы начинаются с нуля, а статика остаётся
        if (now >= _nextUpdate || _nextUpdate - now > Interval) Rebuild();
        return _byAgent.TryGetValue(agent, out Squad squad) ? squad : null;
    }

    private static void Rebuild()
    {
        _nextUpdate = BattleManager.Instance.BattleTime + Interval;
        _squads.Clear();
        _byAgent.Clear();

        foreach (BaseAgent agent in BaseAgent.AllAgents)
        {
            var first = (BaseWarriorAgent)agent;
            if (!first.IsAlive || _byAgent.ContainsKey(first)) continue;

            var squad = new Squad { Team = first.Team };
            Add(squad, first);

            // список растёт по ходу цикла: соседи соседей тоже в группе
            for (int i = 0; i < squad.Members.Count; i++)
                foreach (BaseAgent next in BaseAgent.AllAgents)
                {
                    var other = (BaseWarriorAgent)next;
                    if (other.IsAlive && !_byAgent.ContainsKey(other) && other.Team == squad.Team
                        && Near(squad.Members[i], other, LinkRadius))
                        Add(squad, other);
                }

            Vector3 sum = Vector3.zero;
            foreach (BaseWarriorAgent member in squad.Members) sum += member.transform.position;
            squad.Center = sum / squad.Members.Count;
            _squads.Add(squad);
        }

        foreach (Squad squad in _squads) squad.Rally = FindRally(squad);
    }

    private static void Add(Squad squad, BaseWarriorAgent agent)
    {
        squad.Members.Add(agent);
        _byAgent[agent] = squad;
    }

    private static bool Near(BaseWarriorAgent a, BaseWarriorAgent b, float radius) =>
        (a.transform.position - b.transform.position).sqrMagnitude <= radius * radius;

    private static Squad FindRally(Squad squad)
    {
        float strength = 0f; // раненый считается за половину бойца
        foreach (BaseWarriorAgent member in squad.Members)
            strength += member.Health <= LowHealth ? 0.5f : 1f;

        int enemies = 0;
        foreach (BaseAgent agent in BaseAgent.AllAgents)
        {
            var enemy = (BaseWarriorAgent)agent;
            if (!enemy.IsAlive || enemy.Team == squad.Team) continue;

            foreach (BaseWarriorAgent member in squad.Members)
                if (Near(member, enemy, EnemyRadius)) { enemies++; break; }
        }

        if (enemies < strength * 1.5f || enemies - strength < 2f) return null;

        Squad best = null;
        float bestDistance = RallyRadius;
        foreach (Squad other in _squads)
        {
            if (other == squad || other.Team != squad.Team) continue;
            if (other.Members.Count < MinRallySize || other.Members.Count <= squad.Members.Count) continue;

            float distance = Vector3.Distance(squad.Center, other.Center);
            if (distance <= bestDistance) { best = other; bestDistance = distance; }
        }
        return best;
    }
}

/// <summary> Личное состояние агента: выполняет приказ группы или идёт насмерть. </summary>
public sealed class AIAgentTactics
{
    private const float MaxRetreatTime = 6f; // защита от бесконечной беготни
    private const float RetreatCooldown = 8f;
    private const float ArriveDistance = 3f;

    public TacticStance Stance { get; private set; } = TacticStance.Fight;
    public Vector3 RallyPoint { get; private set; }
    public Squad Squad { get; private set; }
    public bool IsBerserk { get; private set; } // прикрывает отход остальных

    private float _retreatUntil;
    private float _cooldownUntil;

    public void Tick(BaseWarriorAgent self, float composure)
    {
        Squad = SquadSystem.Get(self);
        if (Squad == null || IsBerserk) { Stance = TacticStance.Fight; return; }

        if (Squad.Rally != null) RallyPoint = Squad.Rally.Center;

        if (Stance == TacticStance.Retreat)
        {
            bool arrived = Vector3.Distance(self.transform.position, RallyPoint) <= ArriveDistance;
            if (arrived || BattleManager.Instance.BattleTime >= _retreatUntil)
            {
                Stance = TacticStance.Fight;
                _cooldownUntil = BattleManager.Instance.BattleTime + RetreatCooldown;
            }
        }
        else if (Squad.Rally != null && BattleManager.Instance.BattleTime >= _cooldownUntil)
        {
            if (Random.value < Mathf.Lerp(0.25f, 0.05f, composure)) IsBerserk = true;
            else
            {
                Stance = TacticStance.Retreat;
                _retreatUntil = BattleManager.Instance.BattleTime + MaxRetreatTime;
            }
        }
    }
}