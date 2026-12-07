using UnityEngine;

public class Team
{
    public Color TeamColor { get; }

    // Конструкторы
    public Team(Material material) => TeamColor = material.color;
    public Team(Color color) => TeamColor = color; 


    public static explicit operator Team(Material material) => new Team(material);
    public static explicit operator Team(Color color) => new Team(color);


    // Сравнение по цвету материала на воине
    public static bool operator ==(Team a, Team b) => a?.TeamColor == b?.TeamColor;
    public static bool operator !=(Team a, Team b) => !(a == b);


    public override bool Equals(object obj) => obj is Team other && this == other;
    public override int GetHashCode() => TeamColor.GetHashCode();
    
}