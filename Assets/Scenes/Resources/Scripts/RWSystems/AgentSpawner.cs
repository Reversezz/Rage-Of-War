using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class AgentSpawner : MonoBehaviour
{
    [Header("Префабы (из Project)")]
    [SerializeField] private List<Agent> _agentPrefabList;
    [SerializeField] private List<PlayerAgent> _playerPrefabList;
    //[SerializeField] private PlayerAgent _playerPrefab;

    [Header("Точки спавна команд (по одной на команду, до 5)")]
    [SerializeField] private Transform[] _spawnPoints;

    [SerializeField] private float _spacing = 1.6f; // расстояние между бойцами в строю

    public static event Action AIAgentSpawned;

    /// <summary> Игрок создан: подписчики (камера, UI, контроллер сцены) получают ссылку на него. </summary>
    public static event Action<PlayerAgent> PlayerSpawned;

    private void Start()
    {
        if (!MatchSettings.HasTeams)
        {
            Debug.LogWarning("MatchSettings пуст: сцена запущена без меню. Агенты не созданы.");
            return;
        }

        for (int t = 0; t < MatchSettings.Teams.Count; t++)
        {
            MatchSettings.TeamConfig config = MatchSettings.Teams[t];
            Transform point = _spawnPoints[t % _spawnPoints.Length];

            for (int i = 0; i < config.WarriorsCount; i++)
            {
                Vector3 position = GetSlotPosition(point, i, config.WarriorsCount);

                // Игрок — первый боец первой команды (стоит в первом ряду)
                bool isPlayerSlot = t == 0 && i == 0 && _playerPrefabList != null;

                BaseWarriorAgent agent = isPlayerSlot
                    ? Instantiate(_playerPrefabList[Random.Range(0, _playerPrefabList.Count)], position, point.rotation)
                    : Instantiate(_agentPrefabList[Random.Range(0, _agentPrefabList.Count)], position, point.rotation);

                agent.SetTeam(config.Material);

                AIAgentSpawned?.Invoke();
                if (isPlayerSlot) PlayerSpawned?.Invoke((PlayerAgent)agent);
            }
        }
    }

    /// <summary> Простой строй «коробкой»: центр у точки спавна, следующие ряды позади. </summary>
    private Vector3 GetSlotPosition(Transform point, int index, int total)
    {
        int columns = Mathf.CeilToInt(Mathf.Sqrt(total));
        int row = index / columns;
        int col = index % columns;

        float x = (col - (columns - 1) * 0.5f) * _spacing;
        float z = -row * _spacing;

        return point.position + point.right * x + point.forward * z;
    }
}