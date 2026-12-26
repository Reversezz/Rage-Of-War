using System;
using UnityEngine;

public class BattleManager : MonoBehaviour
{

    public static BattleManager Instance;
    public BattleManager() => Instance = this;

    /// <summary> Время боя (dt) </summary>
    public float BattleTime { get; private set; }


    public event Action<float> OnTick;
        
    private void Update()
    {
        float dt = Time.deltaTime;
        BattleTime += dt;
        OnTick?.Invoke(dt);
    }


    public event Action<float> OnLateTick;

    private void LateUpdate()
    {
        OnLateTick?.Invoke(Time.deltaTime);
    }
}