using UnityEngine;

public class MenuTeamSettings : MonoBehaviour
{
    public const int MaxTeams = 5; // по числу цветов

    [SerializeField] private TeamInfoUI _teamPrefab;       // префаб из Project, не из сцены
    [SerializeField] private RectTransform _slotsRoot;     // TeamsRoot с VerticalLayoutGroup
    [SerializeField] private GameObject _plus;
    [SerializeField] private GameObject _minus;

    private void Start() { for (int i = 0; i < 2; i++) CreateNewTeamSlot(); }

    public void CreateNewTeamSlot()
    {
        if (TeamInfoUI.Teams.Count >= MaxTeams) return;
        Instantiate(_teamPrefab, _slotsRoot);   // Awake у команды добавит её в Teams и выберет цвет
        RefreshButtons();
    }

    public void DeleteTeamSlot()
    {
        if (TeamInfoUI.Teams.Count <= 1) return;
        TeamInfoUI last = TeamInfoUI.Teams[^1];
        TeamInfoUI.Teams.Remove(last); // сразу, Destroy сработает только в конце кадра
        Destroy(last.gameObject);
        RefreshButtons();
    }

    private void RefreshButtons()
    {
        _minus.SetActive(TeamInfoUI.Teams.Count > 2);
        _plus.SetActive(TeamInfoUI.Teams.Count < MaxTeams);
    }
}