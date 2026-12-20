using System;
using System.Globalization;
using System.IO;
using System.Xml.Linq;
using UnityEngine;

/// <summary> Текущие настройки игры: загрузка, сохранение, применение. Живут между сценами. </summary>
public static class GameSettings
{
    public static SettingsData Current { get; private set; } = new();

    public static float EffectsFactor => Current.EffectsVolume / 100f;
    public static float MusicFactor => Current.MusicVolume / 100f;

    // В редакторе: Assets/Scenes/Resources/Menu/MenuSettingsConfig.xml (dataPath = папка Assets, жёсткий путь не нужен).
    // В билде папки Assets нет, поэтому там файл лежит в persistentDataPath.
    private static string FilePath =>
#if UNITY_EDITOR
        Path.Combine(Application.dataPath, "Scenes", "Resources", "Menu", "MenuSettingsConfig.xml");
#else
        Path.Combine(Application.persistentDataPath, "MenuSettingsConfig.xml");
#endif

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Init()
    {
        Debug.Log($"Конфиг настроек: {FilePath}");
        Load();
        ApplyAudio();
        ApplyScreen();
        Localization.SetLanguage(Current.Language);
    }

    public static void ApplyAudio() => AudioListener.volume = Current.GeneralVolume / 100f;

    public static void ApplyScreen()
    {
        string[] size = Current.Screen.Split('x');
        if (size.Length != 2 || !int.TryParse(size[0], out int width) || !int.TryParse(size[1], out int height)) return;
        Screen.SetResolution(width, height, Screen.fullScreenMode);
    }

    public static void Load()
    {
        var data = new SettingsData();
        Current = data;

        if (!File.Exists(FilePath)) { Save(); return; }

        try
        {
            XElement root = XDocument.Load(FilePath).Root;
            XElement general = root.Element("GeneralSettings");
            XElement game = root.Element("GameSettings");
            XElement volume = root.Element("VolumeSettings");
            CultureInfo inv = CultureInfo.InvariantCulture;

            data.Screen = general?.Element("Screen")?.Value.Trim() ?? data.Screen;
            data.Language = Read(general, "Language", "strValue") ?? data.Language;

            MenuSettings.LanguageUI = Localization.LanguageDisplayName;

            if (float.TryParse(Read(game, "MouseSensitivity", "floatValue"), NumberStyles.Float, inv, out float f)) data.MouseSensitivity = f;
            if (int.TryParse(Read(game, "ThirdPersonView", "intValue"), out int i)) data.ThirdPersonView = i;
            if (Enum.TryParse(Read(game, "BlockControlMethod", "strValue"), out BlockControlMethod m)) data.BlockControl = m;
            if (bool.TryParse(Read(game, "FriendlyDamage", "boolValue"), out bool b)) data.FriendlyDamage = b;

            if (int.TryParse(Read(volume, "GeneralVolume", "intValue"), out i)) data.GeneralVolume = i;
            if (int.TryParse(Read(volume, "EffectsVolume", "intValue"), out i)) data.EffectsVolume = i;
            if (int.TryParse(Read(volume, "MusicVolume", "intValue"), out i)) data.MusicVolume = i;
            if (bool.TryParse(Read(volume, "ButtonSounds", "boolValue"), out b)) data.ButtonSounds = b;

            data.Clamp();
        }
        catch (Exception e)
        {
            Debug.LogWarning($"Конфиг повреждён, беру значения по умолчанию: {e.Message}");
            Current = new SettingsData();
            Save();
        }
    }

    public static void Save()
    {
        SettingsData d = Current;
        d.Clamp();

        var doc = new XDocument(new XElement("RWMenu",
            new XElement("GeneralSettings",
                new XElement("Screen", d.Screen),
                Node("Language", "strValue", d.Language)),
            new XElement("GameSettings",
                Node("MouseSensitivity", "floatValue", d.MouseSensitivity), // XML сам пишет точку, а не запятую
                Node("ThirdPersonView", "intValue", d.ThirdPersonView),
                Node("BlockControlMethod", "strValue", d.BlockControl.ToString()),
                Node("FriendlyDamage", "boolValue", d.FriendlyDamage)),
            new XElement("VolumeSettings",
                Node("GeneralVolume", "intValue", d.GeneralVolume),
                Node("EffectsVolume", "intValue", d.EffectsVolume),
                Node("MusicVolume", "intValue", d.MusicVolume),
                Node("ButtonSounds", "boolValue", d.ButtonSounds))));

        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
            doc.Save(FilePath);
        }
        catch (Exception e) { Debug.LogWarning($"Не удалось сохранить настройки: {e.Message}"); }
    }

    private static XElement Node(string name, string attribute, object value) => new(name, new XAttribute(attribute, value));

    private static string Read(XElement section, string name, string attribute) => section?.Element(name)?.Attribute(attribute)?.Value;
}