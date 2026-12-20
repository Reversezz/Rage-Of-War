using System.Collections.Generic;
using UnityEngine;

public class AIAgentHairSelection : MonoBehaviour
{
    [SerializeField] private List<Hair> _agentHairs;
    [SerializeField] private List<Hair> _agentBeards;

    private void Start()
    {
        Hair hair = PickOne(_agentHairs);
        Hair beard = PickOne(_agentBeards);

        // Один цвет и на волосы, и на бороду
        Material[] colors = HairColorMaterials.AllHairColorMaterials;
        Material color = colors[Random.Range(0, colors.Length)];

        SetHairColor(hair, color);
        SetHairColor(beard, color);
    }

    /// <summary> Оставляет один случайный вариант, остальные удаляет со сцены и из списка. </summary>
    private static Hair PickOne(List<Hair> options)
    {
        if (options == null || options.Count == 0) return null;

        Hair chosen = options[Random.Range(0, options.Count)];

        foreach (Hair option in options)
            if (option != chosen) Destroy(option.gameObject);

        options.Clear();
        options.Add(chosen);
        chosen.gameObject.SetActive(true);

        return chosen;
    }

    /// <summary> Присваивает выбранный цвет мешу волос. </summary>
    private static void SetHairColor(Hair hair, Material color)
    {
        // У EmptyHair / EmptyBeard нет MeshRenderer, красить нечего
        if (hair == null || hair.MeshRenderer == null) return;

        Material[] mats = hair.MeshRenderer.sharedMaterials;
        if (mats.Length == 0) return;

        mats[0] = color;
        hair.MeshRenderer.sharedMaterials = mats;
    }
}