using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TeamInfoUI : MonoBehaviour
{
    private static TeamInfoUI Instance;
    private TeamInfoUI() => Instance = this;


    public List<TeamInfoUI> Teams;

    // TMP text команды. Надо при создании указывать нумерацию "Команда X", где X — цифра или число
    [SerializeField] private TMP_Text _teamName;
    public string TeamName // для автоматического заполнения (меняем только текст)
    {
        get => _teamName.text;
        set => _teamName.text = value; // как вариант: "Команда " + цифра_что_передаём_в_string_свойство.ToString();
    }
    [SerializeField] private Image _teamResultColor;
    public Image TeamResultColor // для автоматического заполнения
    {
        get => _teamResultColor;
        set => _teamResultColor = value;
    }

    // Все цвета команд (в том числе из TeamSelector)
    [SerializeField] private List<Sprite> _teamColors;
    public List<Sprite> TeamColors => _teamColors;

    private void Awake()
    {
        TeamName = "Команда " + MenuTeamSettings.LastNameNumeration++; // инкремент увеличивает на 1 уже после создания имени;
        Teams.Add(this);

        if (Teams != null && Teams.Count > 1)
        {
            if (Teams.Count == 2)
            {
                var other = Teams.FirstOrDefault(x => !ReferenceEquals(x, this));

                // Если моя команда такого же цвета, что и у моего врага
                if (other != null && other.TeamResultColor == this.TeamResultColor)
                {
                    // Цвет моей текущей команды (UI спрайт)
                    Color myColor = GetColorFromTeamSprite(this.TeamResultColor.sprite);
                    // Список свободных команд, не включая мою
                    List<Color> teamsListWithoutMe = _teamColors.Select(c => GetColorFromTeamSprite(c)).Where(x => x != myColor).ToList();

                    // Если я выше, то пусть он меняет цвет
                    if (IsHigher(Teams, this, other)) other.TeamResultColor.sprite = GetSpriteFromTeamColor(teamsListWithoutMe[Random.Range(0, teamsListWithoutMe.Count)]);
                    // Если я ниже, то я меняю цвет
                    else this.TeamResultColor.sprite = GetSpriteFromTeamColor(teamsListWithoutMe[Random.Range(0, teamsListWithoutMe.Count)]);
                }
            }

            // Не сработает в принципе, если команд меньше или равно 2-м.
            else if (Teams.Count > 2)
            {
                // Если мой индекс последний
                if (Teams.IndexOf(this) == Teams.IndexOf(Teams.Last()))
                {
                    Color myColor = GetColorFromTeamSprite(this.TeamResultColor.sprite);
                    List<Color> teamsListWithoutMe = _teamColors.Select(c => GetColorFromTeamSprite(c)).Where(x => x != myColor).ToList();
                    this.TeamResultColor.sprite = GetSpriteFromTeamColor(teamsListWithoutMe[Random.Range(0, teamsListWithoutMe.Count)]);
                }                
            }
        }
    }

    private void OnDestroy() 
    {
        Teams.Remove(this);
        MenuTeamSettings.LastNameNumeration--;
    }

    public static Team Team => CreateTeamFromResultTeam(GetColorFromTeamSprite(Instance.TeamResultColor.sprite));

    private static Team CreateTeamFromResultTeam(Color color) => new Team(color);

    private static Color GetColorFromTeamSprite(Sprite sprite)
    {
        switch (sprite.name)
        {
            case "team_BLUE":   return RWTeam.Blue;
            case "team_GREEN":  return RWTeam.Green;
            case "team_ORANGE": return RWTeam.Orange;
            case "team_RED":    return RWTeam.Red;
            case "team_YELLOW": return RWTeam.Yellow;

            default: return new Color(0f, 0f, 0f);
        }
    }

    private static Sprite GetSpriteFromTeamColor(Color color)
    {
        if (color == null) return null;
        foreach (var sprite in Instance._teamColors)
        {
            if (color == GetColorFromTeamSprite(sprite)) return sprite;
        }
        return null;
    }

    // Количество воинов (все элементы и статические свойства для доступа к информации извне)
    [SerializeField] private Slider _warriorsCountSlider;
    [SerializeField] private TMP_Text _warriorsCountUIValue;

    public static Slider WarriorsCountSlider => Instance._warriorsCountSlider;
    public static int WarriorsCountValue => (int)Instance._warriorsCountSlider.value;

    /// <summary> Визуальное значение слайдера количества воинов в настройках команды. </summary>
    public static string WarriorsCountUIValue
    {
        get => Instance._warriorsCountUIValue.text;
        set { if (value == WarriorsCountValue.ToString()) Instance._warriorsCountUIValue.text = value; }
    }

    private static bool IsHigher<T>(List<T> list, T elementA, T elementB)
    {
        int indexA = list.IndexOf(elementA);
        int indexB = list.IndexOf(elementB);

        return !(indexA < 0 && indexB < 0) && indexA > indexB;
    }
}

