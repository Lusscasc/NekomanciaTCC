
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class BotoesResultado : MonoBehaviour
{
    [Header("Nome das Cenas")]
    public string cenaJogo = "Game";
    public string cenaMenu = "MainMenu";

    [Header("Botoes")]
    public Image imagemJogarNovamente;
    public Image imagemVoltarMenu;

    [Header("Textos dos Botoes")]
    public GameObject textoJogarNovamente;
    public GameObject textoVoltarMenu;

    [Header("Animacoes Hover")]
    public AnimacaoBotao animacaoJogarNovamente;
    public AnimacaoBotao animacaoVoltarMenu;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip somClique;

    [Header("Animacao de Clique")]
    public int quantidadePiscadas = 3;
    public float intervaloPiscada = 0.1f;

    private bool transicaoEmAndamento = false;

    public void JogarNovamente()
    {
        if (!transicaoEmAndamento)
        {
            StartCoroutine(
                ExecutarTransicao(
                    imagemJogarNovamente,
                    textoJogarNovamente,
                    animacaoJogarNovamente,
                    cenaJogo
                )
            );
        }
    }

    public void VoltarAoMenu()
    {
        if (!transicaoEmAndamento)
        {
            StartCoroutine(
                ExecutarTransicao(
                    imagemVoltarMenu,
                    textoVoltarMenu,
                    animacaoVoltarMenu,
                    cenaMenu
                )
            );
        }
    }

    private IEnumerator ExecutarTransicao(
        Image imagemBotao,
        GameObject textoBotao,
        AnimacaoBotao animacaoBotao,
        string nomeCena)
    {
        transicaoEmAndamento = true;

        // Para a animacao de hover.
        if (animacaoBotao != null)
        {
            animacaoBotao.PararAnimacao();
        }

        // Reproduz o som de clique.
        if (audioSource != null && somClique != null)
        {
            audioSource.PlayOneShot(somClique);
        }

        // Faz imagem e texto piscarem juntos.
        if (imagemBotao != null)
        {
            for (int i = 0; i < quantidadePiscadas; i++)
            {
                imagemBotao.enabled = false;

                if (textoBotao != null)
                    textoBotao.SetActive(false);

                yield return new WaitForSecondsRealtime(
                    intervaloPiscada
                );

                imagemBotao.enabled = true;

                if (textoBotao != null)
                    textoBotao.SetActive(true);

                yield return new WaitForSecondsRealtime(
                    intervaloPiscada
                );
            }
        }

        // Garante que o jogo nao esteja pausado.
        Time.timeScale = 1f;

        // Carrega a cena escolhida.
        SceneManager.LoadScene(nomeCena);
    }
}
