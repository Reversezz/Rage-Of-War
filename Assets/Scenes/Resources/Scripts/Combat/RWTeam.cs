using UnityEngine;

public struct RWTeam
{
    private static Material _BLUETeamMaterial = Resources.Load<Material>("WarAssets/WarriorsColors/Blue");
    private static Material _GREENTeamMaterial = Resources.Load<Material>("WarAssets/WarriorsColors/Green");
    private static Material _REDTeamMaterial = Resources.Load<Material>("WarAssets/WarriorsColors/Red");
    private static Material _ORANGETeamMaterial = Resources.Load<Material>("WarAssets/WarriorsColors/Orange");
    private static Material _YELLOWTeamMaterial = Resources.Load<Material>("WarAssets/WarriorsColors/Yellow");

    /// <summary> Массив из всех цветов команд. </summary>
    public static Color[] AllRWTeamColors = { Blue, Green, Red, Orange, Yellow };

    // Цвета материалов (например для сравнений или быстрого получения цвета для команды)
    public static Color Blue => _BLUETeamMaterial.color;
    public static Color Green => _GREENTeamMaterial.color;
    public static Color Red => _REDTeamMaterial.color;
    public static Color Orange => _ORANGETeamMaterial.color;
    public static Color Yellow => _YELLOWTeamMaterial.color;

    // Материалы (для раздачи цветов префабам)
    public static Material BlueTeamMaterial => _BLUETeamMaterial;
    public static Material GreenTeamMaterial => _GREENTeamMaterial;
    public static Material RedTeamMaterial => _REDTeamMaterial;
    public static Material OrangeTeamMaterial => _ORANGETeamMaterial;
    public static Material YellowTeamMaterial => _YELLOWTeamMaterial;


    public static Material GetMaterialFromColor(Color color)
    {
        switch (GetRWTeamClassFromColor(color))
        {            
            case RWTeamClass.Blue:   return BlueTeamMaterial;
            case RWTeamClass.Green:  return GreenTeamMaterial;
            case RWTeamClass.Red:    return RedTeamMaterial;
            case RWTeamClass.Orange: return OrangeTeamMaterial;
            case RWTeamClass.Yellow: return YellowTeamMaterial;

            case RWTeamClass.None: return null;
            default: return null;
        }
    }

    public static Color GetMaterialFromColor(Material material)
    {
        switch (GetRWTeamClassFromMaterial(material))
        {
            case RWTeamClass.Blue:   return Blue;
            case RWTeamClass.Green:  return Green;
            case RWTeamClass.Red:    return Red;
            case RWTeamClass.Orange: return Orange;
            case RWTeamClass.Yellow: return Yellow;

            case RWTeamClass.None: return Color.black;
            default: return Color.black;
        }
    }





    private enum RWTeamClass
    {
        None = -1,

        Blue, 
        Green, 
        Red, 
        Orange, 
        Yellow
    }

    private static RWTeamClass GetRWTeamClassFromColor(Color teamColor)
    {
        if      (teamColor == Blue)   return RWTeamClass.Blue;
        else if (teamColor == Green)  return RWTeamClass.Green;
        else if (teamColor == Red)    return RWTeamClass.Red;
        else if (teamColor == Orange) return RWTeamClass.Orange;
        else if (teamColor == Yellow) return RWTeamClass.Yellow;

        else return RWTeamClass.None;
    }

    private static RWTeamClass GetRWTeamClassFromMaterial(Material material)
    {
        if      (material == BlueTeamMaterial)   return RWTeamClass.Blue;
        else if (material == GreenTeamMaterial)  return RWTeamClass.Green;
        else if (material == RedTeamMaterial)    return RWTeamClass.Red;
        else if (material == OrangeTeamMaterial) return RWTeamClass.Orange;
        else if (material == YellowTeamMaterial) return RWTeamClass.Yellow;

        else return RWTeamClass.None;
    }
}