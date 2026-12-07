using UnityEngine;
using UnityEngine.EventSystems;

public class UIButtonSounds : MonoBehaviour, IPointerEnterHandler, IPointerDownHandler
{
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (MenuController.Instance != null) MenuController.Instance.OnButtonHover_SoundEffect();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (MenuController.Instance != null) MenuController.Instance.OnButtonClick_SoundEffect();
    }
}
