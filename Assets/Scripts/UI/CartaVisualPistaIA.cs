
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Nekomancia.Core;

public class CartaVisualPistaIA : MonoBehaviour
{
    [Header("Visual da Carta")]
    public Image imagemCarta;
    public TMP_Text textoNome;

    [Header("Cor depois de atacar")]
    public Color corDepoisDeAgir =
        new Color(0.45f, 0.45f, 0.45f, 1f);

    private CardInstance gatoAtual;
    private Color corOriginal = Color.white;

    private void Awake()
    {
        if (imagemCarta != null)
        {
            corOriginal = imagemCarta.color;
        }
    }

    public void ConfigurarCarta(CardInstance carta)
    {
        gatoAtual = carta;

        if (carta == null || carta.dados == null)
            return;

        bool temArte = carta.dados.arte != null;

        // Configura a imagem.
        if (imagemCarta != null)
        {
            imagemCarta.sprite = carta.dados.arte;
            imagemCarta.enabled = temArte;
            imagemCarta.color = corOriginal;
        }

        // Mostra o nome somente se nao existir arte.
        if (textoNome != null)
        {
            textoNome.text = carta.dados.cardName;
            textoNome.gameObject.SetActive(!temArte);
        }
    }

    private void Update()
    {
        if (imagemCarta == null)
            return;

        if (gatoAtual == null || !gatoAtual.EstaViva)
        {
            imagemCarta.color = corOriginal;
            return;
        }

        imagemCarta.color = gatoAtual.jaAgiu
            ? corDepoisDeAgir
            : corOriginal;
    }

    private void OnDisable()
    {
        if (imagemCarta != null)
        {
            imagemCarta.color = corOriginal;
        }
    }
}
