using System.Collections.Generic;
using UnityEngine;

/// <summary> Настройки матча: заполняются в меню, читаются на сцене боя. Статика переживает смену сцены. </summary>
public static class MatchSettings
{
    public readonly struct TeamConfig
    {
        public readonly Material Material;   // материал команды (ассет, не объект сцены, поэтому не пропадёт)
        public readonly int WarriorsCount;

        public TeamConfig(Material material, int warriorsCount)
        {
            Material = material;
            WarriorsCount = warriorsCount;
        }
    }

    public static readonly List<TeamConfig> Teams = new();

    public static bool HasTeams => Teams.Count > 0;
}