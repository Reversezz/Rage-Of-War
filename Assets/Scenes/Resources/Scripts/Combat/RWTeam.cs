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
}