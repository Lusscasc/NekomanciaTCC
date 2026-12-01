
using UnityEngine;
using Nekomancia.Data;

public class SelecaoDeckManager : MonoBehaviour
{
    public static SelecaoDeckManager Instance { get; private set; }

    [Header("Decks disponiveis")]
    public DeckData deckCulto;
    public DeckData deckOrdem;

    [Header("Deck escolhido pelo jogador")]
    public DeckData deckSelecionado;

    private const string ChaveDeckSalvo = "Nekomancia_DeckSelecionado";

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        CarregarDeckSalvo();
    }

    public void SelecionarCulto()
    {
        SelecionarDeck(deckCulto);
    }

    public void SelecionarOrdem()
    {
        SelecionarDeck(deckOrdem);
    }

    public void SelecionarDeck(DeckData deck)
    {
        if (deck == null)
        {
            Debug.LogWarning("Tentativa de selecionar um deck vazio!");
            return;
        }

        deckSelecionado = deck;

        // Guarda qual deck foi escolhido.
        if (deck == deckCulto)
        {
            PlayerPrefs.SetString(ChaveDeckSalvo, "Culto");
        }
        else if (deck == deckOrdem)
        {
            PlayerPrefs.SetString(ChaveDeckSalvo, "Ordem");
        }
        else
        {
            Debug.LogWarning("Deck nao cadastrado para salvamento.");
            return;
        }

        PlayerPrefs.Save();

        Debug.Log("Deck selecionado e salvo: " + deck.deckName);
    }

    private void CarregarDeckSalvo()
    {
        string deckSalvo = PlayerPrefs.GetString(
            ChaveDeckSalvo,
            "Culto"
        );

        if (deckSalvo == "Ordem" && deckOrdem != null)
        {
            deckSelecionado = deckOrdem;
        }
        else
        {
            deckSelecionado = deckCulto;
        }

        if (deckSelecionado != null)
        {
            Debug.Log(
                "Deck carregado do salvamento: " +
                deckSelecionado.deckName
            );
        }
        else
        {
            Debug.LogWarning(
                "Nenhum deck disponivel! Confira o Inspector."
            );
        }
    }
}
