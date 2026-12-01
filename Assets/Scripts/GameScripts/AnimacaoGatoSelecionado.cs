
using UnityEngine;
using UnityEngine.UI;
using Nekomancia.Managers;
using Nekomancia.Core;

public class AnimacaoGatoSelecionado : MonoBehaviour
{
    [Header("Flutuacao")]
    public float alturaFlutuacao = 4f;
    public float velocidade = 2.5f;

    [Header("Elevacao")]
    public float alturaElevacao = 12f;
    public float suavidade = 8f;

    [Header("Escala")]
    public float escalaSelecionado = 1.05f;

    [Header("Estado do Gato")]
    public GameManager gameManager;
    public int indicePista = 0;
    public Image imagemGato;

    [Header("Cor depois de agir")]
    public Color corDepoisDeAgir =
        new Color(0.45f, 0.45f, 0.45f, 1f);

    private RectTransform rect;
    private Vector2 posicaoOriginal;
    private Vector3 escalaOriginal;

    private Color corOriginal = Color.white;

    private bool selecionado = false;
    private float tempo = 0f;
    private float elevacaoAtual = 0f;
    private float velocidadeElevacao = 0f;

    private void Awake()
    {
        rect = GetComponent<RectTransform>();

        posicaoOriginal = rect.anchoredPosition;
        escalaOriginal = rect.localScale;

        if (imagemGato != null)
            corOriginal = imagemGato.color;
    }

    private void Update()
    {
        AtualizarCorDoGato();

        // Avanca o tempo da flutuacao.
        if (selecionado)
        {
            tempo += Time.deltaTime * velocidade;
        }

        float elevacaoDesejada =
            selecionado ? alturaElevacao : 0f;

        elevacaoAtual = Mathf.SmoothDamp(
            elevacaoAtual,
            elevacaoDesejada,
            ref velocidadeElevacao,
            1f / Mathf.Max(0.01f, suavidade)
        );

        float flutuacao = 0f;

        if (selecionado)
        {
            float intensidade = Mathf.Clamp01(
                elevacaoAtual /
                Mathf.Max(0.01f, alturaElevacao)
            );

            flutuacao =
                (1f - Mathf.Cos(tempo)) * 0.5f *
                alturaFlutuacao * intensidade;
        }

        rect.anchoredPosition =
            posicaoOriginal +
            new Vector2(
                0f,
                elevacaoAtual + flutuacao
            );

        Vector3 escalaDesejada = selecionado
            ? escalaOriginal * escalaSelecionado
            : escalaOriginal;

        float fator = 1f - Mathf.Exp(
            -suavidade * Time.deltaTime
        );

        rect.localScale = Vector3.Lerp(
            rect.localScale,
            escalaDesejada,
            fator
        );
    }

    private void AtualizarCorDoGato()
    {
        if (imagemGato == null)
            return;

        if (gameManager == null ||
            gameManager.estado == null ||
            indicePista < 0 ||
            indicePista >= PlayerState.NumeroDePistas)
        {
            imagemGato.color = corOriginal;
            return;
        }

        CardInstance gato =
            gameManager.estado.jogadores[0]
                .pistas[indicePista];

        if (gato == null || !gato.EstaViva)
        {
            imagemGato.color = corOriginal;
            return;
        }

        imagemGato.color = gato.jaAgiu
            ? corDepoisDeAgir
            : corOriginal;
    }

    public void DefinirSelecionado(bool valor)
    {
        if (selecionado == valor)
            return;

        selecionado = valor;

        if (selecionado)
            tempo = 0f;
    }

    private void OnDisable()
    {
        selecionado = false;
        tempo = 0f;
        elevacaoAtual = 0f;
        velocidadeElevacao = 0f;

        if (rect != null)
        {
            rect.anchoredPosition = posicaoOriginal;
            rect.localScale = escalaOriginal;
        }

        if (imagemGato != null)
            imagemGato.color = corOriginal;
    }
}
