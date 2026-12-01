using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BattleSceneController : MonoBehaviour
{
    [SerializeField] private PlayerAgent _player;
    [SerializeField] private float _delayAfterDeath = 3f;

    private void OnEnable() { if (_player != null) _player.Die += OnPlayerDied; }
    private void OnDisable() { if (_player != null) _player.Die -= OnPlayerDied; }

    private void OnPlayerWon() => StartCoroutine(ReturnToMenu());
    private void OnPlayerDied() => StartCoroutine(ReturnToMenu());

    private IEnumerator ReturnToMenu()
    {
        yield return new WaitForSecondsRealtime(_delayAfterDeath);
        SceneManager.LoadScene("RageOfWarMenu");
    }
}
