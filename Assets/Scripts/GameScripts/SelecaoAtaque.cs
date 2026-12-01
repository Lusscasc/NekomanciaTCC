
using UnityEngine;
using Nekomancia.Managers;
using Nekomancia.Core;

public class SelecaoAtaque : MonoBehaviour
{
    [Header("Gerenciador da Partida")]
    public GameManager gameManager;

    [Header("Animacoes dos Gatos")]
    public AnimacaoGatoSelecionado[] animacoes =
        new AnimacaoGatoSelecionado[3];

    private int pistaSelecionada = -1;
    private CardInstance gatoSelecionado;

    private void Update()
    {
        if (pistaSelecionada == -1)
            return;

        if (!EstaNaFaseDeAcao())
        {
            CancelarSelecao();
            return;
        }

        CardInstance gatoAtual =
            gameManager.estado.jogadores[0]
                .pistas[pistaSelecionada];

        if (gatoAtual != gatoSelecionado ||
            gatoAtual == null ||
            gatoAtual.jaAgiu)
        {
            CancelarSelecao();
        }
    }

    public void SelecionarGato(int indicePista)
    {
        if (!PodeAtacar())
            return;

        if (indicePista < 0 ||
            indicePista >= PlayerState.NumeroDePistas)
            return;

        CardInstance gato =
            gameManager.estado.jogadores[0]
                .pistas[indicePista];

        if (gato == null)
        {
            Debug.Log("Nao existe gato nessa pista.");
            return;
        }

        if (gato.jaAgiu)
        {
            Debug.Log("Esse gato ja atacou nesta rodada.");
            return;
        }

        if (pistaSelecionada == indicePista)
        {
            CancelarSelecao();
            return;
        }

        CancelarSelecao();

        pistaSelecionada = indicePista;
        gatoSelecionado = gato;

        if (indicePista < animacoes.Length &&
            animacoes[indicePista] != null)
        {
            animacoes[indicePista].DefinirSelecionado(true);
        }

        Debug.Log(
            "Gato selecionado: " +
            gato.dados.cardName +
            ". Escolha qualquer gato inimigo."
        );
    }

    public void SelecionarInimigo(int indicePista)
    {
        if (!PodeAtacar())
            return;

        if (pistaSelecionada == -1)
        {
            Debug.Log("Selecione primeiro um gato seu.");
            return;
        }

        if (indicePista < 0 ||
            indicePista >= PlayerState.NumeroDePistas)
            return;

        CardInstance inimigo =
            gameManager.estado.jogadores[1]
                .pistas[indicePista];

        if (inimigo == null)
        {
            Debug.Log("Nao existe inimigo nessa pista.");
            return;
        }

        // Ataca independentemente da pista.
        gameManager.AtacarGato(
            pistaSelecionada,
            indicePista
        );

        CancelarSelecao();
    }

    public void SelecionarPrimeiraPista()
    {
        SelecionarGato(0);
    }

    public void SelecionarSegundaPista()
    {
        SelecionarGato(1);
    }

    public void SelecionarTerceiraPista()
    {
        SelecionarGato(2);
    }

    private void CancelarSelecao()
    {
        if (pistaSelecionada >= 0 &&
            pistaSelecionada < animacoes.Length &&
            animacoes[pistaSelecionada] != null)
        {
            animacoes[pistaSelecionada]
                .DefinirSelecionado(false);
        }

        pistaSelecionada = -1;
        gatoSelecionado = null;
    }

    private bool EstaNaFaseDeAcao()
    {
        return gameManager != null &&
            gameManager.estado != null &&
            gameManager.estado.vencedor == null &&
            gameManager.estado.etapaAtual ==
                EtapaRodada.AcaoJogador;
    }

    private bool PodeAtacar()
    {
        if (!EstaNaFaseDeAcao())
        {
            Debug.Log(
                "So pode atacar na sua Fase de Acao."
            );
            return false;
        }

        return true;
    }
}
