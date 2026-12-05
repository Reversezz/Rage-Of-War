using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenuTeamSettings : MonoBehaviour
{
    [SerializeField] private Image _teamResultColor;
    public Image TeamResultColor // для автоматического заполнения
    {
        get => _teamResultColor;
        set => _teamResultColor = value;
    }

    public static Team Team => CreateTeamFromResultTeam(GetColorFromTeamSprite(Instance.TeamResultColor.sprite));

    private static MenuTeamSettings Instance;
    private MenuTeamSettings() => Instance = this;


    private static Team CreateTeamFromResultTeam(Color color) => new Team(color);

    private static Color GetColorFromTeamSprite(Sprite sprite)
    {
        switch (sprite.name)
        {
            case "team_BLUE": return RWTeam.Blue;
            case "team_GREEN": return RWTeam.Green;
            case "team_ORANGE": return RWTeam.Orange;
            case "team_RED": return RWTeam.Red;
            case "team_YELLOW": return RWTeam.Yellow;

            default: return new Color(0f, 0f, 0f);
        }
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
}

