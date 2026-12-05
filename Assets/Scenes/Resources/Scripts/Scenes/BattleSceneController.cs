using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BattleSceneController : MonoBehaviour
{
    [SerializeField] private PlayerAgent _player;
    [SerializeField] private float _delayAfterDeath = 3f;
    [SerializeField] private float _delayAfterAnyTeamWon = 5f;

    private void OnEnable() 
    {
        if (_player != null) 
        { 
            _player.Die += OnPlayerDied;
            _player.MyTeamWon += OnPlayerWon;
        }
    }

    private void OnDisable()
    {
        if (_player != null)
        {
            _player.Die -= OnPlayerDied;
            _player.MyTeamWon -= OnPlayerWon;
        }
    }

    private void OnPlayerWon() => StartCoroutine(ReturnToMenu(_delayAfterAnyTeamWon));
    private void OnPlayerDied() => StartCoroutine(ReturnToMenu(_delayAfterDeath));

    private IEnumerator ReturnToMenu(float delayTime)
    {
        yield return new WaitForSecondsRealtime(delayTime);
        SceneManager.LoadScene(RWScene.RageOfWarMenu);
    }
}
