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
        if (chosenHair  != null && chosenHair.MeshRenderer  != null
        &&  chosenBeard != null && chosenBeard.MeshRenderer != null)
        {
            // на косе викинга два материала: 1-ый для цвета волос (тот что меняем), 2-ой это цвет резинки что связывает её внизу (меш просто такой)
            if (chosenHair.MeshRenderer.materials.Length > 1)
            {
                Material chosenHairColor = HairColorMaterials.AllHairColorMaterials[Random.Range(0, HairColorMaterials.AllHairColorMaterials.Length)];

                // Прическа
                Material[] mats = chosenHair.MeshRenderer.materials;
                mats[0] = chosenHairColor;
                chosenHair.MeshRenderer.materials = mats;
                // Борода
                chosenBeard.MeshRenderer.material = chosenHairColor;         
            }
            else
            {
                Material chosenHairColor = HairColorMaterials.AllHairColorMaterials[Random.Range(0, HairColorMaterials.AllHairColorMaterials.Length)];
                
                // Прическа
                chosenHair.MeshRenderer.material = chosenHairColor;
                // Борода
                chosenBeard.MeshRenderer.material = chosenHairColor;
            }
        }
        else
        {
            if (chosenHair == null) Debug.Log("Не получил цвет, потому что нет волос.");
            if (chosenBeard == null) Debug.Log("Не получил цвет, потому что нет бороды.");
            if (chosenHair.MeshRenderer == null) Debug.Log("Не получил цвет, потому что МешРендер волос не найден.");
            if (chosenBeard.MeshRenderer == null) Debug.Log("Не получил цвет, потому что МешРендер бороды не найден.");
            else Debug.Log("[ХЗ]");
        }


    }

}