
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Nekomancia.Managers;
using Nekomancia.Core;

public class PortalInvocacao : MonoBehaviour
{
    [Header("Referencias")]
    public GerenciadorSelecaoCartas gerenciador;
    public GameManager gameManager;

    [Header("Configuracao da Pista")]
    public int indicePista;

    [Header("Imagem do Gato")]
    public GameObject imagemGato;

    [Header("Barra de Vida")]
    public BarraVidaUI barraVida;

    [Header("Atributos do Gato")]
    public TMP_Text textoATK;
    public TMP_Text textoDEF;

    private CardInstance gatoAnterior;
    private GameState partidaAnterior;

    private void Update()
    {
        if (gameManager == null ||
            gameManager.estado == null)
            return;

        // Detecta quando uma nova partida comeca.
        if (partidaAnterior != gameManager.estado)
        {
            partidaAnterior = gameManager.estado;
            gatoAnterior = null;

            if (imagemGato != null)
                imagemGato.SetActive(false);

            if (barraVida != null)
                barraVida.ConfigurarGato(null);

            AtualizarAtributos(null);
        }

        if (indicePista < 0 ||
            indicePista >= PlayerState.NumeroDePistas)
            return;

        CardInstance gatoAtual =
            gameManager.estado.jogadores[0]
                .pistas[indicePista];

        // Esconde tudo quando o gato morre
        // ou deixa a pista.
        if (gatoAtual == null || !gatoAtual.EstaViva)
        {
            if (imagemGato != null &&
                imagemGato.activeSelf)
            {
                imagemGato.SetActive(false);
            }

            if (gatoAnterior != null)
            {
                gatoAnterior = null;

                if (barraVida != null)
                    barraVida.ConfigurarGato(null);
            }

            AtualizarAtributos(null);
            return;
        }

        // Atualiza quando outro gato entra na pista.
        if (gatoAtual != gatoAnterior)
        {
            gatoAnterior = gatoAtual;

            if (imagemGato != null)
            {
                Image imagem =
                    imagemGato.GetComponent<Image>();

                if (imagem != null &&
                    gatoAtual.dados.arte != null)
                {
                    imagem.sprite = gatoAtual.dados.arte;
                }

                imagemGato.SetActive(true);
            }

            if (barraVida != null)
                barraVida.ConfigurarGato(gatoAtual);
        }

        // Mantem ATK e DEF atualizados.
        AtualizarAtributos(gatoAtual);
    }

    private void AtualizarAtributos(CardInstance gato)
    {
        if (gato == null || !gato.EstaViva)
        {
            if (textoATK != null)
                textoATK.text = "";

            if (textoDEF != null)
                textoDEF.text = "";

            return;
        }

        if (textoATK != null)
        {
            textoATK.text =
                "ATK " + gato.AtkAtual;
        }

        if (textoDEF != null)
        {
            textoDEF.text =
                "DEF " + gato.DefAtual;
        }
    }

    public void InvocarGato()
    {
        if (gerenciador == null ||
            gameManager == null ||
            imagemGato == null)
        {
            Debug.LogWarning(
                "PortalInvocacao: referencias nao configuradas."
            );
            return;
        }

        if (gameManager.estado == null ||
            gameManager.estado.indiceJogadorAtual != 0)
            return;

        CartaMaoHover carta =
            gerenciador.CartaSelecionada;

        if (carta == null || carta.CartaReal == null)
        {
            Debug.Log("Nenhuma carta selecionada.");
            return;
        }

        CardInstance cartaReal = carta.CartaReal;

        bool sucesso = gameManager.JogarGato(
            cartaReal,
            indicePista
        );

        if (!sucesso)
            return;

        gatoAnterior = cartaReal;

        Image imagem =
            imagemGato.GetComponent<Image>();

        if (imagem != null &&
            cartaReal.dados.arte != null)
        {
            imagem.sprite = cartaReal.dados.arte;
        }

        imagemGato.SetActive(true);

        if (barraVida != null)
            barraVida.ConfigurarGato(cartaReal);

        AtualizarAtributos(cartaReal);

        gerenciador.FinalizarInvocacao();

        Debug.Log(
            "Gato invocado na pista " +
            (indicePista + 1) +
            ": " +
            cartaReal.dados.cardName
        );
    }
}
