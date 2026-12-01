
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BotaoVoltarMenu : MonoBehaviour
{
    [Header("Imagem da casinha")]
    public Image imagemBotao;

    [Header("Audio")]
    public AudioSource audioSource;

    [Header("Transicao")]
    public CanvasGroup painelTransicao;
    public float duracaoTransicao = 0.7f;

    private bool voltando = false;

    public void VoltarMenu()
    {
        if (!voltando)
        {
            StartCoroutine(AnimacaoVoltar());
        }
    }

    private IEnumerator AnimacaoVoltar()
    {
        voltando = true;

        // Toca o som configurado no Audio Source
        if (audioSource != null && audioSource.clip != null)
        {
            audioSource.PlayOneShot(audioSource.clip);
        }

        // Faz a casinha piscar tres vezes
        if (imagemBotao != null)
        {
            for (int i = 0; i < 3; i++)
            {
                imagemBotao.enabled = false;
                yield return new WaitForSecondsRealtime(0.1f);

                imagemBotao.enabled = true;
                yield return new WaitForSecondsRealtime(0.1f);
            }
        }

        // Faz a transicao da tela
        if (painelTransicao != null)
        {
            float tempo = 0f;

            painelTransicao.blocksRaycasts = true;

            while (tempo < duracaoTransicao)
            {
                tempo += Time.unscaledDeltaTime;

                painelTransicao.alpha =
                    Mathf.Clamp01(tempo / duracaoTransicao);

                yield return null;
            }

            painelTransicao.alpha = 1f;
        }

        // Abre o menu principal
        SceneManager.LoadScene("MainMenu");
    }
}
