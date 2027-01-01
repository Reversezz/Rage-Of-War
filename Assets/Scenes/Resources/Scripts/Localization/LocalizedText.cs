using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class LocalizedText : MonoBehaviour
{
    [SerializeField] private string _id;
    public string ID 
    { get => _id; private set => _id = value; }

    private TMP_Text _text;
    private readonly Dictionary<string, object> _variables = new();

    private void Awake()
    {
        if (ID == null || ID == string.Empty || ID == "")
            ID = ToSnakeCase(gameObject.name) + "_text"; 

        Debug.Log("Awake сработал!");
    }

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

    private static string ToSnakeCase(string input)
    {
        if (string.IsNullOrEmpty(input))
            return input;

        var sb = new StringBuilder(input.Length + 8);

        for (int i = 0; i < input.Length; i++)
        {
            char c = input[i];

            if (char.IsUpper(c))
            {
                // Ставим "_" перед заглавной, если это не первый символ
                // и предыдущий символ не "_" (чтобы не было двойных подчёркиваний)
                if (i > 0 && input[i - 1] != '_')
                    sb.Append('_');

                sb.Append(char.ToLowerInvariant(c));
            }
            else
            {
                sb.Append(c);
            }
        }

        return sb.ToString();
    }
}