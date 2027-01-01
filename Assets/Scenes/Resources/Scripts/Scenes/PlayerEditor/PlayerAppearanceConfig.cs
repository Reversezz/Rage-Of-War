using System.IO;
using System.Xml.Linq;
using UnityEngine;



/// <summary> Загрузка и сохранение PlayerAppearanceConfig.xml. </summary>
public static class PlayerAppearanceConfig
{
    public class Data
    {
        public float Height = 1f;
        public int Skin = 1;
        public int Hair = 1;
        public int Beard = 1; 
        public int HairColor = 1;
    }

    private static string FilePath =>
#if UNITY_EDITOR
        Path.Combine(Application.dataPath, "Scenes", "Resources", "Menu", "PlayerAppearanceConfig.xml");
#else
        Path.Combine(Application.persistentDataPath, "PlayerAppearanceConfig.xml");
#endif

    public static Data Load()
    {
        var data = new Data();
        if (!File.Exists(FilePath)) return data;

        XElement root = XDocument.Load(FilePath).Root;

        data.Height = Mathf.Clamp((float?)root.Element("Height")?.Attribute("floatValue") ?? data.Height, 0.89f, 1.11f);
        data.Skin =   Mathf.Clamp((int?)root.Element("Skin")?.Attribute("intValue") ?? data.Skin, 1, 4);
        data.Hair =   Mathf.Clamp((int?)root.Element("Hair")?.Attribute("intValue") ?? data.Hair, 1, 10);
        data.Beard =  Mathf.Clamp((int?)root.Element("Beard")?.Attribute("intValue") ?? data.Beard, 1, 9);
        data.HairColor = Mathf.Clamp((int?)root.Element("HairColor")?.Attribute("intValue") ?? data.HairColor, 1, 5);
        return data;
    }

    public static void Save(Data data)
    {
        new XDocument(new XElement("PAConfig",
            new XElement("Height", new XAttribute("floatValue", data.Height)),
            new XElement("Skin", new XAttribute("intValue", data.Skin)),
            new XElement("Hair", new XAttribute("intValue", data.Hair)),
            new XElement("Beard", new XAttribute("intValue", data.Beard)),
            new XElement("HairColor", new XAttribute("intValue", data.HairColor))))
            .Save(FilePath); // из XDocument метод.
    }
}