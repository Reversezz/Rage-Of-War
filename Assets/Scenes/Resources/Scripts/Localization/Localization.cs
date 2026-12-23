using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;
using UnityEngine;

/// <summary> Строки интерфейса из xml (Resources/Localization/&lt;Язык&gt;.xml). Язык = имя файла. </summary>
public static class Localization
{
    public const string FallbackLanguage = "Russian"; // из него берём строки, которых нет в выбранном языке
    private const string Folder = "Menu/Languages/";

    /// <summary> Язык сменился: все LocalizedText обновляются сами. </summary>
    public static event Action LanguageChanged;

    public static string Language { get; private set; } = FallbackLanguage;
    /// <summary> Как язык называется для игрока (атрибут displayName в xml): «Русский», «English». </summary>
    public static string LanguageDisplayName { get; private set; } = "Русский";

    private static Dictionary<string, string> _current = new();
    private static Dictionary<string, string> _fallback;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() { LanguageChanged = null; _fallback = null; _current = new(); }

    public static void SetLanguage(string language)
    {
        _fallback ??= Read(FallbackLanguage, out _);

        var strings = Read(language, out string displayName);
        if (strings.Count == 0)
        {
            Debug.LogWarning($"Язык '{language}' не загрузился, беру {FallbackLanguage}");
            language = FallbackLanguage;
            strings = _fallback;
            Read(FallbackLanguage, out displayName);
        }

        Language = language;
        LanguageDisplayName = displayName;
        _current = strings;
        LanguageChanged?.Invoke();
    }

    public static string Get(string id)
    {
        if (_current.TryGetValue(id, out string value)) return value;
        if (_fallback != null && _fallback.TryGetValue(id, out value)) return value;
        return $"[{id}]"; // сразу видно на экране, что строки нет
    }

    /// <summary> Строка с подстановкой: Get( [id строки: "это {TAG}"], ("TAG", 5) ) -> заменит {TAG} на 5. </summary>
    public static string Get(string id, IReadOnlyDictionary<string, object> variables)
    {
        string text = Get(id);
        if (variables == null) return text;

        foreach (var pair in variables)
            text = text.Replace("{" + pair.Key + "}", string.Format(CultureInfo.InvariantCulture, "{0}", pair.Value));
        return text;
    }

    private static Dictionary<string, string> Read(string language, out string displayName)
    {
        displayName = language;
        var result = new Dictionary<string, string>();

        var asset = Resources.Load<TextAsset>(Folder + language);
        if (asset == null)
        {
            Debug.LogWarning($"Нет файла Resources/{Folder}{language}.xml");
            return result;
        }

        try
        {
            XElement root = XDocument.Parse(asset.text.TrimStart('\uFEFF')).Root;
            displayName = root.Element("Language")?.Value.Trim() ?? language;

            // Все строки локализации в xml
            XElement[] texts = root.Element("Texts").Elements("Text").ToArray();

            foreach (XElement element in texts)
            {
                string id = (string)element.Attribute("id");
                if (!string.IsNullOrEmpty(id)) result[id] = (string)element.Attribute("text");
            }
        }
        catch (Exception e)
        {
            Debug.LogError($"Ошибка в {language}.xml: {e.Message}");
        }

        return result;
    }
}