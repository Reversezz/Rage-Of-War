using System.Collections.Generic;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class LocalizedText : MonoBehaviour
{
    [SerializeField] private string _id;
    public string ID => _id;

    private TMP_Text _text;
    private readonly Dictionary<string, object> _variables = new();

    private void OnEnable()
    {
        Localization.LanguageChanged += Refresh;
        Refresh();
    }

    private void OnDisable() => Localization.LanguageChanged -= Refresh;

    /// <summary> Задаёт значение для {tag} и сразу обновляет текст. </summary>
    public LocalizedText SetVariable(string tag, object value)
    {
        _variables[tag] = value;
        Refresh();
        return this;
    }

    public void Refresh()
    {
        if (string.IsNullOrEmpty(_id)) return;

        // Лениво, потому что SetVariable может прийти раньше Awake/OnEnable этого компонента
        if (_text == null) _text = GetComponent<TMP_Text>();
        _text.text = Localization.Get(_id, _variables);
    }
}