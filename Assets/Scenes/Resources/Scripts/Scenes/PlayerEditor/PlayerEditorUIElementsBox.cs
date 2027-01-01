using System.Collections.Generic;
using UnityEngine;

public class PlayerEditorUIElementsBox : MonoBehaviour
{
    [SerializeField] private List<PlayerEditorUIElement> _playerEditorUIElementsList;
    public List<PlayerEditorUIElement> PlayerEditorUIElementsList => _playerEditorUIElementsList;

    public void SetPlayerEditorUIElementOn(PlayerEditorUIElement uiElement) => uiElement.gameObject.SetActive(true);
    public void SetPlayerEditorUIElementOff(PlayerEditorUIElement uiElement) => uiElement.gameObject.SetActive(false);
}