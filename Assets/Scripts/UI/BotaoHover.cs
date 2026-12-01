using UnityEngine;
using UnityEngine.EventSystems;

public class BotaoHover : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler
{
    public MainMenuController menuController;

    public void OnPointerEnter(PointerEventData eventData)
    {
        menuController.OnPointerEnter(eventData);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        menuController.OnPointerExit(eventData);
    }
}