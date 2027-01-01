using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Прикреплён на объекте родителе всех последующих - PlayerAppearanceConfigurationMenu.
public class PlayerEditor : MonoBehaviour
{
    /// <summary> Список всех изображений агентов (вкл/выкл) </summary>
    public PlayerEditorUIElementsBox AgentsBox;
    /// <summary> Список всех изображений волос (вкл/выкл) </summary>
    public PlayerEditorUIElementsBox HairsBox;
    /// <summary> Список всех изображений бород (вкл/выкл) </summary>
    public PlayerEditorUIElementsBox BeardsBox;
    /// <summary> Список всех цветов волос (вкл/выкл) </summary>
    public PlayerEditorUIElementsBox HairColorsBox;

    public static event Action HeightNumChanged;
    public static event Action SkinNumChanged;
    public static event Action HairsNumChanged;
    public static event Action BeardsNumChanged;
    public static event Action HairColorsNumChanged;

    [SerializeField] private Slider _heightSlider;
    [SerializeField] private Slider _skinSlider;
    [SerializeField] private Slider _hairsSlider;
    [SerializeField] private Slider _beardsSlider;
    [SerializeField] private Slider _hairColorSlider;

    [SerializeField] private TMP_Text _skinUIValue;
    [SerializeField] private TMP_Text _hairsUIValue;
    [SerializeField] private TMP_Text _beardsUIValue;
    [SerializeField] private TMP_Text _hairColorsUIValue;

    // Значения настроек для сборки конфига
    public float HeightValue => _heightSlider.value;
    public int SkinValue => (int) _skinSlider.value;
    public int HairValue => (int) _hairsSlider.value;
    public int BeardValue => (int) _beardsSlider.value;
    public int HairColorValue => (int) _hairColorSlider.value;


    private void Awake()
    {
        SetupSlider(_heightSlider, 0.89f, 1.11f, false);
        SetupSlider(_skinSlider, 1, AgentsBox.PlayerEditorUIElementsList.Count, true);
        SetupSlider(_hairsSlider, 1, HairsBox.PlayerEditorUIElementsList.Count, true);
        SetupSlider(_beardsSlider, 1, BeardsBox.PlayerEditorUIElementsList.Count, true);
        SetupSlider(_hairColorSlider, 1, HairColorsBox.PlayerEditorUIElementsList.Count, true);

        _heightSlider.onValueChanged.AddListener(_    => { Refresh(); HeightNumChanged?.Invoke(); });
        _skinSlider.onValueChanged.AddListener(_      => { Refresh(); SkinNumChanged?.Invoke(); });
        _hairsSlider.onValueChanged.AddListener(_     => { Refresh(); HairsNumChanged?.Invoke(); });
        _beardsSlider.onValueChanged.AddListener(_    => { Refresh(); BeardsNumChanged?.Invoke(); });
        _hairColorSlider.onValueChanged.AddListener(_ => { Refresh(); HairColorsNumChanged?.Invoke(); });
    }

    // При каждом открытии окна показываем то, что сохранено
    private void OnEnable()
    {
        PlayerAppearanceConfig.Data data = PlayerAppearanceConfig.Load();

        // Без событий, чтобы не играли звуки слайдеров
        _heightSlider.SetValueWithoutNotify(data.Height);
        _skinSlider.SetValueWithoutNotify(data.Skin);
        _hairsSlider.SetValueWithoutNotify(data.Hair);
        _beardsSlider.SetValueWithoutNotify(data.Beard);
        _hairColorSlider.SetValueWithoutNotify(data.HairColor);

        Refresh();
    }

    // Повешен на кнопку сохранения (сработает при нажатии)
    public void SaveToPlayerAppearanceConfig()
    {
        PlayerAppearanceConfig.Save(new PlayerAppearanceConfig.Data
        {
            Height = HeightValue,
            Skin = SkinValue,
            Hair = HairValue,
            Beard = BeardValue,
            HairColor = HairColorValue
        });
    }

    private static void SetupSlider(Slider slider, float min, float max, bool wholeNumbers)
    {
        slider.wholeNumbers = wholeNumbers;
        slider.minValue = min;
        slider.maxValue = max;
    }

    private void Refresh()
    {
        _skinUIValue.text = SkinValue.ToString();
        _hairsUIValue.text = HairValue.ToString();
        _beardsUIValue.text = BeardValue.ToString();
        _hairColorsUIValue.text = HairColorValue.ToString();

        Show(AgentsBox, SkinValue - 1);
        Show(HairsBox, HairValue - 1);
        Show(BeardsBox, BeardValue - 1);
        Show(HairColorsBox, HairColorValue - 1);

        ResizeAgents();
    }

    private static void Show(PlayerEditorUIElementsBox box, int index)
    {
        for (int i = 0; i < box.PlayerEditorUIElementsList.Count; i++)
        {
            PlayerEditorUIElement element = box.PlayerEditorUIElementsList[i];

            if (i == index) box.SetPlayerEditorUIElementOn(element);
            else            box.SetPlayerEditorUIElementOff(element);
        }
    }

    // Значения RectTransform объекта Agents при 160 и 200 см
    private void ResizeAgents()
    {
        var rect = (RectTransform) AgentsBox.transform;
        float t = Mathf.InverseLerp(0.89f, 1.11f, HeightValue);

        rect.anchoredPosition = Vector2.Lerp(new Vector2(12.247f, -158.214f), new Vector2(40.896f, -93.604f), t);
        rect.sizeDelta = Vector2.Lerp(new Vector2(233.908f, 527.515f), new Vector2(291.207f, 656.737f), t);
    }
}