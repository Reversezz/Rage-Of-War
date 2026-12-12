using UnityEngine;

/// <summary> Красит кожу агента материалом команды. </summary>
public class AgentTeamPaint : MonoBehaviour
{
    [SerializeField] private BaseWarriorAgent _agent;
    [SerializeField] private SkinnedMeshRenderer _bodyRenderer;  // SkinnedMeshRenderer меша агента
    [SerializeField] private int _skinMaterialIndex = 0;         // номер слота кожи в списке Materials

    private void Awake()
    {
        if (_agent == null) _agent = GetComponent<BaseWarriorAgent>();
    }

    private void Start()
    {
        if (_agent == null || _bodyRenderer == null) return;

        // sharedMaterials возвращает копию массива: меняем слот и присваиваем весь массив обратно
        Material[] mats = _bodyRenderer.sharedMaterials;

        if (_skinMaterialIndex < 0 || _skinMaterialIndex >= mats.Length)
        {
            Debug.LogError($"{name}: нет слота материала {_skinMaterialIndex} (всего {mats.Length})");
            return;
        }

        mats[_skinMaterialIndex] = RWTeam.GetMaterialFromColor(_agent.Team.TeamColor);
        _bodyRenderer.sharedMaterials = mats;
    }
}