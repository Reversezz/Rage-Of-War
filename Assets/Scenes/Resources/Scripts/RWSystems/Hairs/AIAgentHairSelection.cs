using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class AIAgentHairSelection : MonoBehaviour
{
    [SerializeField] private List<Hair> _agentHairs;
    [SerializeField] private List<Hair> _agentBeards;

    private Transform agentHair;
    private Transform agentBeard;


    private void Awake()
    {
        var agent = transform.root.GetComponent<Agent>();
        agentHair = agent.Hair;
        agentBeard = agent.Beard;
    }


    private void Start()
    {
        if (_agentHairs == null || _agentBeards == null) return;

        Hair chosenHair = null;
        Hair chosenBeard = null;

        // Выбираем волосы для ИИ агента и удаляем всё лишнее
        if (_agentHairs.Count > 1)
        {
            chosenHair = _agentHairs[Random.Range(0, _agentHairs.Count)];
            chosenHair.gameObject.SetActive(true);

            List<Hair> notNeededHairs = _agentHairs.Where(hair => hair != chosenHair).ToList();

            foreach (var notNeededHair in notNeededHairs)
            {
                if (agentHair.TryGetComponent(out Hair hair) && hair != chosenHair)
                {
                    _agentHairs.Remove(hair);
                    Destroy(hair);
                }
            }
        }
        else if (_agentBeards.Count == 1) _agentHairs[0].gameObject.SetActive(true);


        // Выбираем бороду для ИИ агента и удаляем всё лишнее        
        if (_agentBeards.Count > 1)
        {
            chosenBeard = _agentBeards[Random.Range(0, _agentBeards.Count)];
            chosenBeard.gameObject.SetActive(true);

            List<Hair> notNeededBeards = _agentBeards.Where(beard => beard != chosenBeard).ToList();

            foreach (var notNeededBeard in notNeededBeards)
            {
                if (agentBeard.TryGetComponent(out Hair beard) && beard != chosenBeard)
                {
                    _agentBeards.Remove(beard);
                    Destroy(beard);
                }
            }
        }
        else if (_agentBeards.Count == 1) _agentBeards[0].gameObject.SetActive(true);

                
        // Если прически были выбраны — назначаем им цвет
        if (chosenHair != null && chosenBeard != null)
        {
            // Рандомно выбираем цвет волос
            Material chosenHairColor = HairColorMaterials.AllHairColorMaterials[Random.Range(0, HairColorMaterials.AllHairColorMaterials.Length)];

            // Подбор цвета только бороде
            if (chosenHair.name.Contains("Empty")) SetHairColorMaterial(chosenBeard, chosenHairColor);            

            // Подбор цвета только волосам
            else if (chosenBeard.name.Contains("Empty")) SetHairColorMaterial(chosenHair, chosenHairColor);            

            // Подбор цвета и волосам, и бороде
            else
            {
                // Волосы
                SetHairColorMaterial(chosenHair, chosenHairColor);
                // Борода
                SetHairColorMaterial(chosenBeard, chosenHairColor);
            }            
        }
    }


    private void SetHairColorMaterial(Hair hair, Material chosenHairColor)
    {
        if (hair.MeshRenderer.materials.Length > 1)
        {
            Material[] mats = hair.MeshRenderer.materials;
            mats[0] = chosenHairColor;
            hair.MeshRenderer.materials = mats;
        }

        else hair.MeshRenderer.material = chosenHairColor;
    }

}