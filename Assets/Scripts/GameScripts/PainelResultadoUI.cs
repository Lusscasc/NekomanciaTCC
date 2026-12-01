
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Nekomancia.Managers;
using Nekomancia.Core;

public class PainelResultadoUI : MonoBehaviour
{
    [Header("Gerenciador da Partida")]
    public GameManager gameManager;

    [Header("Painel")]
    public GameObject painelResultado;

    [Header("Imagem do Resultado")]
    public Image imagemResultado;
    public Sprite spriteVitoria;
    public Sprite spriteDerrota;

    [Header("Texto")]
    public TMP_Text textoDescricao;

    private GameState partidaAtual;
    private bool resultadoMostrado = false;

    private void Start()
    {
        if (painelResultado != null)
            painelResultado.SetActive(false);
    }

    private void Update()
    {
        if (gameManager == null ||
            gameManager.estado == null)
            return;

        // Detecta uma nova partida.
        if (partidaAtual != gameManager.estado)
        {
            partidaAtual = gameManager.estado;
            resultadoMostrado = false;

            if (painelResultado != null)
                painelResultado.SetActive(false);
        }

        if (resultadoMostrado)
            return;

        if (gameManager.estado.vencedor == null)
            return;

        MostrarResultado();
    }

    private void MostrarResultado()
    {
        bool jogadorVenceu =
            gameManager.estado.vencedor ==
            gameManager.estado.jogadores[0];

        if (imagemResultado != null)
        {
            imagemResultado.sprite = jogadorVenceu
                ? spriteVitoria
                : spriteDerrota;
        }

        if (textoDescricao != null)
        {
            textoDescricao.text = jogadorVenceu
                ? "Seus gatos dominaram a arena!"
                : "A magia dos seus gatos chegou ao fim...";
        }

        resultadoMostrado = true;

        if (painelResultado != null)
            painelResultado.SetActive(true);
    }
}
