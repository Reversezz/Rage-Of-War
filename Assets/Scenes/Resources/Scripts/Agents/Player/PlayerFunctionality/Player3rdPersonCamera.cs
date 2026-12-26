using Unity.Cinemachine;
using UnityEngine;

public class Player3rdPersonCamera : MonoBehaviour
{
    [SerializeField] CinemachineCamera _cinemachineCamera;

    private void OnEnable() => AgentSpawner.PlayerSpawned += OnPlayerSpawned;
    private void OnDisable() => AgentSpawner.PlayerSpawned -= OnPlayerSpawned;

    private void Awake() => _cinemachineCamera = GetComponent<CinemachineCamera>();

    private void OnPlayerSpawned(PlayerAgent player)
    {
        PlayerCameraRoot cameraRoot = player.GetComponentInChildren<PlayerCameraRoot>();

        if (cameraRoot == null)
        {
            Debug.LogError("На игроке нет PlayerCameraRoot!");
            return;
        }

        _cinemachineCamera.Target.TrackingTarget = cameraRoot.transform;
        _cinemachineCamera.Lens.FieldOfView = GameSettings.Current.ThirdPersonView;
    }
}