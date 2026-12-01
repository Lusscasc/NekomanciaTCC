
using UnityEngine;
using UnityEngine.EventSystems;

public class CliqueCartaInimiga :
    MonoBehaviour, IPointerClickHandler
{
    public SelecaoAtaque selecaoAtaque;
    public int indicePista;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button !=
            PointerEventData.InputButton.Left)
            return;

        if (selecaoAtaque == null)
            return;

        selecaoAtaque.SelecionarInimigo(indicePista);
    }
}
