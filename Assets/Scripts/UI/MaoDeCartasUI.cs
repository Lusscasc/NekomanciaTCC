
using UnityEngine;
using TMPro;
using Nekomancia.Core;
using Nekomancia.Managers;
using System.Collections;
using System.Collections.Generic;

public class MaoDeCartasUI : MonoBehaviour
{
    [Header("Referencias")]
    public GameManager gameManager;
    public GerenciadorSelecaoCartas gerenciadorSelecao;
    public CartaMaoHover cartaPrefab;
    public RectTransform areaCartas;

    [Header("Organizacao da mao")]
    public float distanciaEntreCartas = 150f;
    public float posicaoY = -65f;

    [Header("Animacao de compra")]
    public RectTransform origemBaralho;
    public float duracaoAnimacao = 0.6f;
    public float escalaInicialCompra = 0.6f;

    private readonly List<CartaMaoHover> cartasVisuais =
        new List<CartaMaoHover>();

    private readonly HashSet<CardInstance> cartasEmAnimacao =
        new HashSet<CardInstance>();

    private bool maoCriada = false;
    private int quantidadeAnterior = -1;

    void Update()
    {
        if (gameManager == null || gameManager.estado == null)
            return;

        int quantidadeAtual =
            gameManager.estado.jogadores[0].mao.Count;

        // So atualiza quando a quantidade de cartas mudar.
        if (!maoCriada || quantidadeAtual != quantidadeAnterior)
        {
            SincronizarMao();
        }
    }

    private void SincronizarMao()
    {
        var jogador = gameManager.estado.jogadores[0];

        // Remove cartas que nao estao mais na mao.
        for (int i = cartasVisuais.Count - 1; i >= 0; i--)
        {
            CartaMaoHover visual = cartasVisuais[i];

            if (visual == null)
            {
                cartasVisuais.RemoveAt(i);
                continue;
            }

            if (!jogador.mao.Contains(visual.CartaReal))
            {
                cartasEmAnimacao.Remove(visual.CartaReal);
                cartasVisuais.RemoveAt(i);

                Destroy(visual.gameObject);
            }
        }

        // Cria as novas cartas.
        foreach (CardInstance cartaReal in jogador.mao)
        {
            bool existe = false;

            foreach (CartaMaoHover visual in cartasVisuais)
            {
                if (visual != null && visual.CartaReal == cartaReal)
                {
                    existe = true;
                    break;
                }
            }

            if (existe)
                continue;

            CartaMaoHover novaCarta =
                Instantiate(cartaPrefab, areaCartas);

            novaCarta.gameObject.SetActive(true);
            novaCarta.name = "Carta_" + cartaReal.dados.cardName;
            novaCarta.gerenciador = gerenciadorSelecao;
            novaCarta.DefinirCartaReal(cartaReal);

            // Mostra o nome somente quando nao existe arte.
            TMP_Text texto =
                novaCarta.GetComponentInChildren<TMP_Text>(true);

            if (texto != null)
            {
                bool temArte =
                    cartaReal.dados.arte != null;

                texto.text = cartaReal.dados.cardName;
                texto.gameObject.SetActive(!temArte);
            }

            cartasVisuais.Add(novaCarta);

            // Animacao apenas para compras posteriores.
            if (maoCriada && origemBaralho != null)
            {
                cartasEmAnimacao.Add(cartaReal);
                StartCoroutine(AnimarCompra(novaCarta, cartaReal));
            }
        }

        ReorganizarMao();

        quantidadeAnterior = jogador.mao.Count;
        maoCriada = true;
    }

    private void ReorganizarMao()
    {
        int quantidade = cartasVisuais.Count;

        for (int i = 0; i < quantidade; i++)
        {
            CartaMaoHover carta = cartasVisuais[i];

            if (carta == null)
                continue;

            if (cartasEmAnimacao.Contains(carta.CartaReal))
                continue;

            float posicaoX =
                (i - (quantidade - 1) / 2f) *
                distanciaEntreCartas;

            carta.DefinirPosicaoInicial(
                new Vector2(posicaoX, posicaoY)
            );
        }
    }

    private IEnumerator AnimarCompra(
        CartaMaoHover carta,
        CardInstance cartaReal)
    {
        RectTransform rect = carta.GetComponent<RectTransform>();

        Vector3 posicaoMundo = origemBaralho.position;

        Vector2 inicio =
            areaCartas.InverseTransformPoint(posicaoMundo);

        int indice = cartasVisuais.IndexOf(carta);
        int quantidade = cartasVisuais.Count;

        float posicaoX =
            (indice - (quantidade - 1) / 2f) *
            distanciaEntreCartas;

        Vector2 destino = new Vector2(posicaoX, posicaoY);

        float tempo = 0f;

        // Sincroniza tambem a posicao interna do CartaMaoHover.
        carta.DefinirPosicaoInicial(inicio);

        rect.localScale =
            Vector3.one * escalaInicialCompra;

        CanvasGroup grupo = carta.GetComponent<CanvasGroup>();

        if (grupo == null)
            grupo = carta.gameObject.AddComponent<CanvasGroup>();

        grupo.blocksRaycasts = false;

        while (tempo < duracaoAnimacao)
        {
            tempo += Time.deltaTime;

            float t = Mathf.Clamp01(
                tempo / Mathf.Max(0.01f, duracaoAnimacao)
            );

            t = t * t * (3f - 2f * t);

            Vector2 posicao =
                Vector2.Lerp(inicio, destino, t);

            // Mantem o destino do CartaMaoHover sincronizado.
            carta.DefinirPosicaoInicial(posicao);

            rect.localScale =
                Vector3.Lerp(
                    Vector3.one * escalaInicialCompra,
                    Vector3.one,
                    t
                );

            yield return null;
        }

        carta.DefinirPosicaoInicial(destino);
        rect.localScale = Vector3.one;

        grupo.blocksRaycasts = true;

        cartasEmAnimacao.Remove(cartaReal);

        ReorganizarMao();
    }
}
