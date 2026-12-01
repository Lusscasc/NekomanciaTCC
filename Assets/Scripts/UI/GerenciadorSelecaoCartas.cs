
using UnityEngine;

public class GerenciadorSelecaoCartas : MonoBehaviour
{
    [Header("Carta selecionada atualmente")]
    [SerializeField]
    private CartaMaoHover cartaSelecionada;

    public CartaMaoHover CartaSelecionada
    {
        get { return cartaSelecionada; }
    }

    public void SelecionarCarta(CartaMaoHover carta)
    {
        if (carta == null)
            return;

        // Se outra carta estava selecionada,
        // ela precisa voltar para a mao.
        if (cartaSelecionada != null &&
            cartaSelecionada != carta)
        {
            cartaSelecionada.CancelarSelecaoExterna();
        }

        cartaSelecionada = carta;

        Debug.Log(
            "Carta selecionada: " + carta.gameObject.name
        );
    }

    public void RemoverSelecao(CartaMaoHover carta)
    {
        if (cartaSelecionada == carta)
        {
            cartaSelecionada = null;
        }
    }

    public void FinalizarInvocacao()
    {
        if (cartaSelecionada == null)
            return;

        CartaMaoHover cartaInvocada = cartaSelecionada;

        cartaSelecionada = null;

        cartaInvocada.FinalizarInvocacao();
    }
}
