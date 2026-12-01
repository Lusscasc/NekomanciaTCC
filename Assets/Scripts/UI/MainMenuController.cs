
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class MainMenuController : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler
{
    [Header("Botao Start")]
    public RectTransform botaoStart;
    public Image imagemStart;

    [Header("Botao Decks")]
    public Image imagemDecks;
    public AnimacaoBotao animacaoDecks;

    [Header("Animacao Hover")]
    public float escalaHover = 1.12f;
    public float velocidadeAnimacao = 10f;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip somClique;

    [Header("Transicao")]
    public CanvasGroup painelTransicao;
    public float duracaoTransicao = 0.7f;

    private Vector3 escalaOriginal;
    private bool mouseEmCima = false;
    private bool iniciandoJogo = false;

    void Start()
    {
        escalaOriginal = botaoStart.localScale;
    }

    void Update()
    {
        if (iniciandoJogo)
            return;

        Vector3 escalaDestino = mouseEmCima
            ? escalaOriginal * escalaHover
            : escalaOriginal;

        botaoStart.localScale = Vector3.Lerp(
            botaoStart.localScale,
            escalaDestino,
            Time.deltaTime * velocidadeAnimacao
        );
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        mouseEmCima = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        mouseEmCima = false;
    }

    // =========================
    // BOTAO START
    // =========================

    public void IniciarJogo()
    {
        if (!iniciandoJogo)
        {
            StartCoroutine(AnimacaoIniciar());
        }
    }

    IEnumerator AnimacaoIniciar()
    {
        iniciandoJogo = true;

        if (audioSource != null && somClique != null)
        {
            audioSource.PlayOneShot(somClique);
        }

        for (int i = 0; i < 3; i++)
        {
            imagemStart.enabled = false;
            yield return new WaitForSeconds(0.1f);

            imagemStart.enabled = true;
            yield return new WaitForSeconds(0.1f);
        }

        float tempo = 0f;

        painelTransicao.blocksRaycasts = true;

        while (tempo < duracaoTransicao)
        {
            tempo += Time.deltaTime;

            painelTransicao.alpha =
                Mathf.Clamp01(tempo / duracaoTransicao);

            yield return null;
        }

        painelTransicao.alpha = 1f;

        SceneManager.LoadScene("Game");
    }

    // =========================
    // BOTAO DECKS
    // =========================

    public void AbrirDecks()
    {
        if (!iniciandoJogo)
        {
            StartCoroutine(AbrirDecksComSom());
        }
    }

    IEnumerator AbrirDecksComSom()
    {
        iniciandoJogo = true;

        if (animacaoDecks != null)
        {
            animacaoDecks.PararAnimacao();
        }

        if (audioSource != null && somClique != null)
        {
            audioSource.PlayOneShot(somClique);
        }

        if (imagemDecks != null)
        {
            for (int i = 0; i < 3; i++)
            {
                imagemDecks.enabled = false;
                yield return new WaitForSeconds(0.1f);

                imagemDecks.enabled = true;
                yield return new WaitForSeconds(0.1f);
            }
        }

        float tempo = 0f;

        painelTransicao.blocksRaycasts = true;

        while (tempo < duracaoTransicao)
        {
            tempo += Time.deltaTime;

            painelTransicao.alpha =
                Mathf.Clamp01(tempo / duracaoTransicao);

            yield return null;
        }

        painelTransicao.alpha = 1f;

        SceneManager.LoadScene("MeusDecks");
    }

    // =========================
    // BOTAO SAIR
    // =========================

    public void SairJogo()
    {
        if (!iniciandoJogo)
        {
            StartCoroutine(SairComSom());
        }
    }

    IEnumerator SairComSom()
    {
        iniciandoJogo = true;

        if (audioSource != null && somClique != null)
        {
            audioSource.PlayOneShot(somClique);

            yield return new WaitForSecondsRealtime(
                somClique.length
            );
        }

        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}
