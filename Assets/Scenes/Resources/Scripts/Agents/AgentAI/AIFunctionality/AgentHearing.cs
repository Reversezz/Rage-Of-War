using UnityEngine;

/// <summary>
/// «Слух»: помнит, откуда донёсся звук. Сам ничего не двигает: Agent берёт Point и поворачивается/идёт.
/// </summary>
public sealed class AgentHearing
{
    private const float InvestigateTime = 4f; // сколько ищем источник, потом забываем

    public bool IsActive => _timeLeft > 0f;
    
    public Vector3 Point { get; private set; }

    private float _timeLeft;
    private float _delay; // «осознаёт» звук (время реакции)

    public void Hear(Vector3 point, float reactionDelay)
    {
        bool wasActive = _timeLeft > 0f;
        Point = point;                 // свежий звук уточняет точку
        _timeLeft = InvestigateTime;
        if (!wasActive) _delay = reactionDelay;
    }

    public void Cancel()
    {
        _timeLeft = 0f;
        _delay = 0f;
    }

    /// <returns> true, когда агент должен реагировать прямо сейчас. </returns>
    public bool Tick(float dt)
    {
        if (_timeLeft <= 0f) return false;
        if (_delay > 0f) { _delay -= dt; return false; }

        _timeLeft -= dt;
        return true;
    }
}