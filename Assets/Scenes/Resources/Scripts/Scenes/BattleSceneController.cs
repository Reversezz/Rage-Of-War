using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BattleSceneController : MonoBehaviour
{
    private PlayerAgent _player;

    public RWSoundManager _battleSoundManager;

    public static int AgentsOnTickCountCalls = 0;

    [SerializeField] private float _delayAfterDeath = 3f;
    [SerializeField] private float _delayAfterAnyTeamWon = 5f;

    private void OnEnable() => AgentSpawner.PlayerSpawned += OnPlayerSpawned;

    private void OnDisable()
    {
        AgentSpawner.PlayerSpawned -= OnPlayerSpawned;
        if (_player != null) { _player.Die -= OnPlayerDied; _player.MyTeamWon -= OnPlayerWon; }
    }

    private void Start()
    {
        _battleSoundManager.ApplyMusicVolume();
        _battleSoundManager.PlayMusicLoop(SoundLibrary.BattleMusic);
    }


    private void OnPlayerSpawned(PlayerAgent player)
    {
        _player = player;
        _player.Die += OnPlayerDied;
        _player.MyTeamWon += OnPlayerWon;
    }

    private void OnPlayerWon() => StartCoroutine(ReturnToMenu(_delayAfterAnyTeamWon));
    private void OnPlayerDied() => StartCoroutine(ReturnToMenu(_delayAfterDeath));

    private IEnumerator ReturnToMenu(float delayTime)
    {
        yield return new WaitForSecondsRealtime(delayTime);
        Debug.Log($"Количество вызовов OnTick за бой: {AgentsOnTickCountCalls}");
        AgentsOnTickCountCalls = 0;
        SceneManager.LoadScene(RWScene.RageOfWarMenu);
    }
}
