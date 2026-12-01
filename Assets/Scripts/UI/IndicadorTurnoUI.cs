
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Nekomancia.Core;
using Nekomancia.Managers;

public class IndicadorTurnoUI : MonoBehaviour
{
    [Header("Gerenciador da Partida")]
    public GameManager gameManager;

    [Header("Painel do Indicador")]
    public CanvasGroup painelIndicador;

    [Header("Imagem do Titulo")]
    public Image imagemTitulo;

    [Header("Sprites")]
    public Sprite spriteSeuTurno;
    public Sprite spriteTurnoOponente;

    [Header("Texto da Fase")]
    public TMP_Text textoFase;

    [Header("Tempo da Animacao")]
    public float duracaoEntrada = 0.35f;
    public float tempoExibicao = 1.8f;
    public float duracaoSaida = 0.35f;

    [Header("Escala da Animacao")]
    public float escalaInicial = 0.7f;

    private Coroutine animacaoAtual;

    private GameState partidaAnterior;
    private EtapaRodada ultimaEtapa;

    private bool etapaInicializada = false;

    private RectTransform rectTransform;

    private void Awake()
    {
        if (painelIndicador == null)
        {
            Debug.LogError(
                "IndicadorTurnoUI: Painel Indicador nao configurado!"
            );
            return;
        }

        rectTransform =
            painelIndicador.GetComponent<RectTransform>();

        painelIndicador.alpha = 0f;
        painelIndicador.interactable = false;
        painelIndicador.blocksRaycasts = false;

        if (rectTransform != null)
        {
            rectTransform.localScale = Vector3.one;
        }
    }

    private void Update()
    {
        if (gameManager == null ||
            gameManager.estado == null ||
            painelIndicador == null)
        {
            return;
        }

        GameState estadoAtual = gameManager.estado;

        // Detecta uma nova partida ou uma nova etapa.
        if (partidaAnterior != estadoAtual ||
            !etapaInicializada ||
            ultimaEtapa != estadoAtual.etapaAtual)
        {
            partidaAnterior = estadoAtual;
            ultimaEtapa = estadoAtual.etapaAtual;
            etapaInicializada = true;

            MostrarEtapa(estadoAtual.etapaAtual);
        }
    }

    private void MostrarEtapa(EtapaRodada etapa)
    {
        if (painelIndicador == null)
            return;

        switch (etapa)
        {
            case EtapaRodada.PreparacaoJogador:

                if (imagemTitulo != null &&
                    spriteSeuTurno != null)
                {
                    imagemTitulo.sprite = spriteSeuTurno;
                }

                if (textoFase != null)
                {
                    textoFase.text = "SUA PREPARACAO!";
                }

                break;

            case EtapaRodada.AcaoJogador:

                if (imagemTitulo != null &&
                    spriteSeuTurno != null)
                {
                    imagemTitulo.sprite = spriteSeuTurno;
                }

                if (textoFase != null)
                {
                    textoFase.text = "SUA FASE DE ACAO!";
                }

                break;

            case EtapaRodada.PreparacaoIA:

                if (imagemTitulo != null &&
                    spriteTurnoOponente != null)
                {
                    imagemTitulo.sprite = spriteTurnoOponente;
                }

                if (textoFase != null)
                {
                    textoFase.text =
                        "PREPARACAO DO OPONENTE!";
                }

                break;

            case EtapaRodada.AcaoIA:

                if (imagemTitulo != null &&
                    spriteTurnoOponente != null)
                {
                    imagemTitulo.sprite = spriteTurnoOponente;
                }

                if (textoFase != null)
                {
                    textoFase.text = "ACAO DO OPONENTE!";
                }

                break;
        }

        // Interrompe uma animacao anterior.
        if (animacaoAtual != null)
        {
            StopCoroutine(animacaoAtual);
        }

        animacaoAtual = StartCoroutine(
            AnimarIndicador()
        );
    }

    private IEnumerator AnimarIndicador()
    {
        painelIndicador.alpha = 0f;

        painelIndicador.interactable = false;
        painelIndicador.blocksRaycasts = false;

        if (rectTransform != null)
        {
            rectTransform.localScale =
                Vector3.one * escalaInicial;
        }

        // ENTRADA
        float tempo = 0f;

        while (tempo < duracaoEntrada)
        {
            tempo += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(
                tempo / Mathf.Max(0.01f, duracaoEntrada)
            );

            float suave = t * t * (3f - 2f * t);

            painelIndicador.alpha = suave;

            if (rectTransform != null)
            {
                rectTransform.localScale = Vector3.Lerp(
                    Vector3.one * escalaInicial,
                    Vector3.one,
                    suave
                );
            }

            yield return null;
        }

        painelIndicador.alpha = 1f;

        if (rectTransform != null)
        {
            rectTransform.localScale = Vector3.one;
        }

        // TEMPO NA TELA
        yield return new WaitForSecondsRealtime(
            tempoExibicao
        );

        // SAIDA
        tempo = 0f;

        while (tempo < duracaoSaida)
        {
            tempo += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(
                tempo / Mathf.Max(0.01f, duracaoSaida)
            );

            painelIndicador.alpha = 1f - t;

            if (rectTransform != null)
            {
                rectTransform.localScale = Vector3.Lerp(
                    Vector3.one,
                    Vector3.one * escalaInicial,
                    t
                );
            }

            yield return null;
        }

        painelIndicador.alpha = 0f;

        if (rectTransform != null)
        {
            rectTransform.localScale = Vector3.one;
        }

        animacaoAtual = null;
    }
}
