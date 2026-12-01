
using UnityEngine;
using Nekomancia.Data;
using Nekomancia.Managers;

public class IniciadorPartida : MonoBehaviour
{
    [Header("Gerenciador da partida")]
    public GameManager gameManager;

    void Start()
    {
        if (gameManager == null)
        {
            Debug.LogError(
                "IniciadorPartida: GameManager nao configurado!"
            );
            return;
        }

        SelecaoDeckManager selecao = SelecaoDeckManager.Instance;

        if (selecao == null)
        {
            Debug.LogError(
                "IniciadorPartida: SelecaoDeckManager nao encontrado! " +
                "Inicie pela cena MainMenu."
            );
            return;
        }

        DeckData deckJogador = selecao.deckSelecionado;
        DeckData deckAdversario = null;

        if (deckJogador == null)
        {
            Debug.LogError(
                "IniciadorPartida: nenhum deck foi selecionado!"
            );
            return;
        }

        // Escolhe automaticamente o deck oposto.
        if (deckJogador == selecao.deckCulto)
        {
            deckAdversario = selecao.deckOrdem;
        }
        else if (deckJogador == selecao.deckOrdem)
        {
            deckAdversario = selecao.deckCulto;
        }

        if (deckAdversario == null)
        {
            Debug.LogError(
                "IniciadorPartida: nao foi possivel encontrar " +
                "o deck adversario. Confira os decks no " +
                "SelecaoDeckManager da cena MainMenu."
            );
            return;
        }

        gameManager.IniciarPartida(
            deckJogador,
            deckAdversario
        );

        Debug.Log(
            "Deck do jogador: " + deckJogador.deckName
        );

        Debug.Log(
            "Deck do adversario: " + deckAdversario.deckName
        );
    }
}
