using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

// Нужно прикрепить лишь TeamInfoUI.
public class MenuTeamSettings : MonoBehaviour
{
    // Само TeamInfoUI хранилище (объект) для UI элементов
    public GameObject GameObject => _teamInfoUI.transform.gameObject;

    // Корневой Empty элемент со всеми UI компонентами команды и её данными.
    [SerializeField] private TeamInfoUI _teamInfoUI;
    public TeamInfoUI TeamInfoUI => _teamInfoUI;

    public RectTransform ThisRectTransform => this.gameObject.GetComponent<RectTransform>();

    // Кнопки добавление и удаление
    [SerializeField] private RectTransform _plus_minus;
    [SerializeField] private GameObject _minus;


    private List<TeamInfoUI> _teamsList = new List<TeamInfoUI>();

    private void Start()
    {
        _teamsList.Add(TeamInfoUI);
    }

    private void FixedUpdate()
    {
        if (_teamsList?.Count > 1) _minus.SetActive(true);
        else _minus.SetActive(false);
    }

    // Сколько отступаем по оси Y
    private const float SlotOffsetY = -114f;
    private const float PlusMinusPanelOffsetY = -105f;


    public void CreateNewTeamSlot()
    {
        RectTransform newSlotPosition = (_teamsList.Count > 1) ?
                                         _teamsList.LastOrDefault().GetComponent<RectTransform>() :
                                         _teamsList.FirstOrDefault().GetComponent<RectTransform>();

        RectTransform newPlusMinusPanelPosition = _plus_minus;
              
        newSlotPosition.position = new Vector3
        (
            newSlotPosition.position.x, 
            newSlotPosition.position.y + SlotOffsetY, 
            newSlotPosition.position.z
        );

        newPlusMinusPanelPosition.position = new Vector3
        (
            newPlusMinusPanelPosition.position.x,
            newPlusMinusPanelPosition.position.y + PlusMinusPanelOffsetY,
            newPlusMinusPanelPosition.position.z
        );

        // Создание объекта со смещением
        Instantiate(GameObject, newSlotPosition.position, newSlotPosition.rotation, ThisRectTransform);

        // Смещаем панель добавления/удаления новых команд
        _plus_minus = newPlusMinusPanelPosition;
    }

    public void DeleteTeamSlot()
    {
        int lastElIndex = _teamsList.IndexOf(_teamsList.Last());
        Destroy(_teamsList[lastElIndex]);

        RectTransform newPlusMinusPanelPosition = _plus_minus;

        newPlusMinusPanelPosition.position = new Vector3
        (
            newPlusMinusPanelPosition.position.x,
            newPlusMinusPanelPosition.position.y - PlusMinusPanelOffsetY,
            newPlusMinusPanelPosition.position.z
        );

        _plus_minus = newPlusMinusPanelPosition;
    }
}

