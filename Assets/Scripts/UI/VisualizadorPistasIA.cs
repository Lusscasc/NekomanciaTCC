
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using Nekomancia.Managers;
using Nekomancia.Core;

public class VisualizadorPistasIA : MonoBehaviour
{
    [Header("Gerenciador da Partida")]
    public GameManager gameManager;

    [Header("Portais da IA")]
    public RectTransform[] portais = new RectTransform[3];

    [Header("Prefab da Carta")]
    public GameObject cartaPistaIAPrefab;

    [Header("Origem da Invocacao")]
    public RectTransform origemInvocacao;

    [Header("Posicao da Carta na Pista")]
    public Vector2 deslocamentoCarta = new Vector2(0, 125);

    [Header("Animacao")]
    public float duracaoAnimacao = 0.6f;
    public float escalaInicial = 0.6f;

    private CardInstance[] cartasAnteriores =
        new CardInstance[3];

    private GameObject[] cartasVisuais =
        new GameObject[3];

    private Coroutine[] animacoes =
        new Coroutine[3];

    private GameState partidaAnterior;

    private void Update()
    {
        if (gameManager == null ||
            gameManager.estado == null)
        {
            return;
        }

        if (partidaAnterior != gameManager.estado)
        {
            LimparCartas();
            partidaAnterior = gameManager.estado;
        }

        var jogadorIA = gameManager.estado.jogadores[1];

        for (int i = 0; i < cartasVisuais.Length; i++)
        {
            CardInstance cartaAtual = jogadorIA.pistas[i];

            if (cartaAtual == cartasAnteriores[i] &&
                (cartaAtual == null || cartasVisuais[i] != null))
            {
                continue;
            }

            cartasAnteriores[i] = cartaAtual;

            if (animacoes[i] != null)
            {
                StopCoroutine(animacoes[i]);
                animacoes[i] = null;
            }

            if (cartasVisuais[i] != null)
            {
                cartasVisuais[i].SetActive(false);
                Destroy(cartasVisuais[i]);
                cartasVisuais[i] = null;
            }

            if (cartaAtual == null || !cartaAtual.EstaViva)
            {
                continue;
            }

            if (i >= portais.Length ||
                portais[i] == null ||
                cartaPistaIAPrefab == null)
            {
                continue;
            }

            GameObject novaCarta = Instantiate(
                cartaPistaIAPrefab,
                portais[i],
                false
            );

            novaCarta.name =
                "CartaIA_" + cartaAtual.dados.cardName;

            novaCarta.SetActive(true);

            RectTransform rect =
                novaCarta.GetComponent<RectTransform>();

            if (rect == null)
            {
                Debug.LogError(
                    "CartaPistaIAPrefab precisa de RectTransform!"
                );

                Destroy(novaCarta);
                continue;
            }

            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);

            rect.sizeDelta = new Vector2(180, 260);
            rect.anchoredPosition = deslocamentoCarta;
            rect.localRotation = Quaternion.identity;
            rect.localScale = Vector3.one;

            // Nome da carta.
            // Busca o texto diretamente no objeto principal,
            // evitando confundir com o texto da vida.
            TMP_Text texto =
                novaCarta.GetComponent<TMP_Text>();

            if (texto == null)
            {
                Transform objetoNome =
                    novaCarta.transform.Find("Text (TMP)");

                if (objetoNome != null)
                    texto = objetoNome.GetComponent<TMP_Text>();
            }

            if (texto != null)
            {
                texto.text = cartaAtual.dados.cardName;
            }

            // Configura a arte do gato.
            CartaVisualPistaIA visual =
                novaCarta.GetComponent<CartaVisualPistaIA>();

            if (visual != null)
            {
                visual.ConfigurarCarta(cartaAtual);
            }

            // NOVO: conecta a barra de vida ao gato da IA.
            BarraVidaUI barraVida =
                novaCarta.GetComponentInChildren<BarraVidaUI>(true);

            if (barraVida != null)
            {
                barraVida.ConfigurarGato(cartaAtual);
            }
            else
            {
                Debug.LogWarning(
                    "BarraVidaUI nao encontrada no prefab da IA!"
                );
            }

            // Configura os cliques.
            CanvasGroup grupo =
                novaCarta.GetComponent<CanvasGroup>();

            if (grupo == null)
            {
                grupo = novaCarta.AddComponent<CanvasGroup>();
            }

            grupo.alpha = 1f;
            grupo.interactable = true;
            grupo.blocksRaycasts = true;

            Graphic[] graficos =
                novaCarta.GetComponentsInChildren<Graphic>(true);

            foreach (Graphic grafico in graficos)
            {
                grafico.raycastTarget = false;
            }

            Image imagemClicavel =
                novaCarta.GetComponent<Image>();

            if (imagemClicavel == null)
            {
                imagemClicavel = novaCarta.AddComponent<Image>();
                imagemClicavel.color =
                    new Color(1f, 1f, 1f, 0f);
            }

            imagemClicavel.raycastTarget = true;

            CliqueCartaInimiga clique =
                novaCarta.GetComponent<CliqueCartaInimiga>();

            if (clique == null)
            {
                clique =
                    novaCarta.AddComponent<CliqueCartaInimiga>();
            }

            clique.indicePista = i;

            clique.selecaoAtaque =
                FindFirstObjectByType<SelecaoAtaque>();

            if (clique.selecaoAtaque == null)
            {
                Debug.LogWarning(
                    "SelecaoAtaque nao encontrado na cena!"
                );
            }

            cartasVisuais[i] = novaCarta;

            animacoes[i] = StartCoroutine(
                AnimarInvocacao(i, rect, grupo)
            );
        }
    }

    private void LimparCartas()
    {
        for (int i = 0; i < cartasVisuais.Length; i++)
        {
            if (animacoes[i] != null)
            {
                StopCoroutine(animacoes[i]);
                animacoes[i] = null;
            }

            if (cartasVisuais[i] != null)
            {
                cartasVisuais[i].SetActive(false);
                Destroy(cartasVisuais[i]);
                cartasVisuais[i] = null;
            }

            cartasAnteriores[i] = null;
        }
    }

    private IEnumerator AnimarInvocacao(
        int indice,
        RectTransform rect,
        CanvasGroup grupo)
    {
        Vector3 destino =
            portais[indice].TransformPoint(
                portais[indice].rect.center +
                deslocamentoCarta
            );

        Vector3 inicio = destino;

        if (origemInvocacao != null)
        {
            inicio = origemInvocacao.position;
        }

        Vector3 escalaFinal = Vector3.one;

        Vector3 escalaComeco =
            escalaFinal * escalaInicial;

        rect.position = inicio;
        rect.localScale = escalaComeco;

        grupo.alpha = 1f;

        float tempo = 0f;

        float duracao =
            Mathf.Max(0.01f, duracaoAnimacao);

        while (tempo < duracao)
        {
            tempo += Time.deltaTime;

            float t = Mathf.Clamp01(tempo / duracao);

            float suave = t * t * (3f - 2f * t);

            rect.position = Vector3.Lerp(
                inicio,
                destino,
                suave
            );

            rect.localScale = Vector3.Lerp(
                escalaComeco,
                escalaFinal,
                suave
            );

            yield return null;
        }

        rect.anchoredPosition = deslocamentoCarta;
        rect.localScale = escalaFinal;
        grupo.alpha = 1f;

        animacoes[indice] = null;
    }
}
