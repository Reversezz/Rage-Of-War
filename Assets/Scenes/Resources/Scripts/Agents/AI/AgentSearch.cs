using System;
using UnityEngine;
using Random = UnityEngine.Random;

/// <summary>
/// «Осмотр местности»: что агент делает, пока у него нет цели и он ничего не слышит.
/// Ничего не двигает сам: выдаёт флаги движения и скорость поворота, а Agent их применяет.
/// </summary>
public sealed class AgentSearch
{
    /// <summary> Куда идём (относительно тела). </summary>
    public MovementControlFlags Flags { get; private set; } = MovementControlFlags.Idle;

    /// <summary> Поворот, град/с: плюс — вправо, минус — влево. </summary>
    public float TurnSpeed { get; private set; }

    /// <summary> Врагов не осталось: агент стоит, пока его не разбудит звук или удар. </summary>
    public bool IsStanding { get; private set; }

    private enum Pattern
    {
        BackAwayTurning, // поворот в сторону + шаг назад (отходит и осматривает поле)
        ArcStrafe,       // поворот и шаг в ту же сторону (полукруг)
        Drift,           // без поворота, медленно в любую сторону
        LookAround       // стоит на месте и осматривается
    }

    private const float MinDuration = 1.5f;
    private const float MaxDuration = 3.5f;
    private const float RecheckWhenStanding = 1.5f;

    private readonly Func<bool> _enemiesLeft;
    private float _timeLeft;

    /// <param name="enemiesLeft">Остались ли враги на карте. Вызывается только при смене решения.</param>
    public AgentSearch(Func<bool> enemiesLeft) => _enemiesLeft = enemiesLeft;

    /// <summary> Сбросить: на следующем тике агент выберет новое действие. </summary>
    public void Reset()
    {
        Flags = MovementControlFlags.Idle;
        TurnSpeed = 0f;
        _timeLeft = 0f;
    }

    public void Tick(float dt)
    {
        _timeLeft -= dt;
        if (_timeLeft > 0f) return;

        Decide();
    }

    private void Decide()
    {
        // Победили (или врагов нет): замираем, раз в пару секунд перепроверяем
        if (!_enemiesLeft())
        {
            IsStanding = true;
            Flags = MovementControlFlags.Idle;
            TurnSpeed = 0f;
            _timeLeft = RecheckWhenStanding;
            return;
        }

        IsStanding = false;
        _timeLeft = Random.Range(MinDuration, MaxDuration);

        float side = Random.value < 0.5f ? -1f : 1f;      // -1 влево, +1 вправо
        float turn = Random.Range(15f, 35f) * side;

        switch (RollPattern())
        {
            case Pattern.BackAwayTurning:
                Flags = MovementControlFlags.MoveBackward;
                TurnSpeed = turn;
                break;

            case Pattern.ArcStrafe:
                Flags = side > 0f ? MovementControlFlags.MoveRight : MovementControlFlags.MoveLeft;
                TurnSpeed = turn;
                break;

            case Pattern.Drift:
                Flags = RandomDirection();
                TurnSpeed = 0f;
                break;

            default: // LookAround
                Flags = MovementControlFlags.Idle;
                TurnSpeed = turn * 1.5f;
                break;
        }
    }

    private static Pattern RollPattern()
    {
        float r = Random.value;
        if (r < 0.25f) return Pattern.BackAwayTurning;
        if (r < 0.50f) return Pattern.ArcStrafe;
        if (r < 0.80f) return Pattern.Drift;
        return Pattern.LookAround;
    }

    private static MovementControlFlags RandomDirection()
    {
        switch (Random.Range(0, 4))
        {
            case 0: return MovementControlFlags.MoveForward;
            case 1: return MovementControlFlags.MoveBackward;
            case 2: return MovementControlFlags.MoveLeft;
            default: return MovementControlFlags.MoveRight;
        }
    }
}