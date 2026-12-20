using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Splines;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class TeamInfoUI : MonoBehaviour
{
    /// <summary> Все команды в меню (общий список на всех). </summary>
    public static readonly List<TeamInfoUI> Teams = new();

    /// <summary> Любой слайдер количества бойцов сменил целое значение (для звука). </summary>
    public static event Action<float> WarriorsCountChanged;

    [SerializeField] private TMP_Text _teamName;
    [SerializeField] private Image _teamResultColor;
    [SerializeField] private List<Sprite> _teamColors;
    [SerializeField] private Slider _warriorsCountSlider;
    [SerializeField] private TMP_Text _warriorsCountUIValue;

    //public List<EventCallback> allEventTriggerComponents;

    private int _shownCount = -1;

    // На случай отключённого Domain Reload: статика не должна переживать запуск
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() { Teams.Clear(); WarriorsCountChanged = null; }

    public string TeamName
    {
        get => _teamName.text;
        set => _teamName.text = value;
    }

    public int WarriorsCount => (int)_warriorsCountSlider.value;

    /// <summary> Текущий спрайт цвета. overrideSprite возвращает активный (override, а если его нет — обычный). </summary>
    public Sprite CurrentSprite => _teamResultColor.overrideSprite;

    /// <summary> Команда для спавна (сравнение идёт по цвету материала). </summary>
    public Team GetTeam() => new Team(GetTeamColor());

    private void Awake()
    {
        Teams.Add(this);
        TeamName = $"{Localization.Get(id: "team_name_text")} " + Teams.Count;

        _warriorsCountSlider.onValueChanged.AddListener(OnCountChanged);
        RefreshCountText();


        // Первая команда остаётся с цветом из префаба, остальные берут свободный
        if (Teams.Count > 1) PickFreeColor();
    }

    private void OnDestroy() => Teams.Remove(this);

    private void OnCountChanged(float _)
    {
        if (RefreshCountText()) WarriorsCountChanged?.Invoke(WarriorsCount);
    }

    /// <returns> true, если число на экране реально изменилось. </returns>
    private bool RefreshCountText()
    {
        if (!(WarriorsCount == _shownCount))
        {
            _shownCount = WarriorsCount;
            _warriorsCountUIValue.text = WarriorsCount.ToString();
            return true;
        }
        return false;
    }

    private void PickFreeColor()
    {
        // Сравниваем по имени спрайта: надёжнее, чем по ссылке
        var used = new HashSet<string>();
        foreach (var team in Teams)
            if (team != this && team.CurrentSprite != null) used.Add(team.CurrentSprite.name);

        var free = _teamColors.Where(s => !used.Contains(s.name)).ToList();
        if (free.Count == 0) return; // цвета кончились

        _teamResultColor.overrideSprite = free[Random.Range(0, free.Count)];
    }

    /// <summary> Цвет команды по выбранному спрайту. </summary>
    public Color GetTeamColor()
    {
        Sprite s = CurrentSprite;
        if (s == null) return Color.black;

        switch (s.name)
        {
            case "team_BLUE":   return RWTeam.Blue;
            case "team_GREEN":  return RWTeam.Green;
            case "team_ORANGE": return RWTeam.Orange;
            case "team_RED":    return RWTeam.Red;
            case "team_YELLOW": return RWTeam.Yellow;
            default:            return Color.black;
        }
    }

    /// <summary> Материал команды по выбранному спрайту. </summary>
    public Material GetTeamMaterial()
    {
        Sprite s = CurrentSprite;
        if (s == null) return null;

        switch (s.name)
        {
            case "team_BLUE":   return RWTeam.BlueTeamMaterial;
            case "team_GREEN":  return RWTeam.GreenTeamMaterial;
            case "team_ORANGE": return RWTeam.OrangeTeamMaterial;
            case "team_RED":    return RWTeam.RedTeamMaterial;
            case "team_YELLOW": return RWTeam.YellowTeamMaterial;
            default:            return null;
        }
    }
}