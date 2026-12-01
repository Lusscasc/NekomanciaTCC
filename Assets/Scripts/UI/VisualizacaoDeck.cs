
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class VisualizacaoDeck : MonoBehaviour
{
    [Header("Imagem principal")]
    [SerializeField] private Image imagemPrincipal;

    [Header("Arte geral do deck")]
    [SerializeField] private Sprite imagemDeck;

    [Header("Imagens individuais dos gatos")]
    [SerializeField] private Sprite gato1;
    [SerializeField] private Sprite gato2;
    [SerializeField] private Sprite gato3;

    [Header("Texto da barrinha")]
    [SerializeField] private TMP_Text nomeDeck;

    [Header("Nomes")]
    [SerializeField] private string nomeOriginalDeck;
    [SerializeField] private string nomeGato1;
    [SerializeField] private string nomeGato2;
    [SerializeField] private string nomeGato3;

    [Header("Efeito sonoro")]
    [SerializeField] private AudioSource audioSelecao;

    [Header("Transicao suave")]
    [SerializeField] private CanvasGroup canvasGroupImagem;
    [SerializeField] private float duracaoTransicao = 0.3f;

    [Header("Brilho magico")]
    [SerializeField] private Image brilhoMagico;
    [SerializeField] private float intensidadeBrilho = 0.25f;
    [SerializeField] private float duracaoBrilho = 0.3f;

    private int gatoSelecionado = -1;
    private Coroutine transicaoAtual;
    private Coroutine brilhoAtual;

    private void Start()
    {
        MostrarDeck();
    }

    public void SelecionarGato(int numeroGato)
    {
        if (numeroGato < 1 || numeroGato > 3)
        {
            Debug.LogWarning("Numero de gato invalido!");
            return;
        }

        // Se clicar no mesmo gato, volta ao deck
        if (gatoSelecionado == numeroGato)
        {
            gatoSelecionado = -1;
            TrocarVisual(imagemDeck, nomeOriginalDeck);
            TocarSomSelecao();
            return;
        }

        Sprite imagemEscolhida = null;
        string nomeEscolhido = "";

        switch (numeroGato)
        {
            case 1:
                imagemEscolhida = gato1;
                nomeEscolhido = nomeGato1;
                break;

            case 2:
                imagemEscolhida = gato2;
                nomeEscolhido = nomeGato2;
                break;

            case 3:
                imagemEscolhida = gato3;
                nomeEscolhido = nomeGato3;
                break;
        }

        if (imagemEscolhida == null)
        {
            Debug.LogWarning("Configure a imagem do gato!");
            return;
        }

        gatoSelecionado = numeroGato;
        TrocarVisual(imagemEscolhida, nomeEscolhido);
        TocarSomSelecao();
    }

    private void TrocarVisual(Sprite novaImagem, string novoNome)
    {
        if (imagemPrincipal == null || novaImagem == null)
        {
            Debug.LogWarning("Configure a imagem principal!");
            return;
        }

        if (transicaoAtual != null)
        {
            StopCoroutine(transicaoAtual);
            transicaoAtual = null;
        }

        if (brilhoAtual != null)
        {
            StopCoroutine(brilhoAtual);
            brilhoAtual = null;
        }

        EsconderBrilho();

        if (canvasGroupImagem != null && duracaoTransicao > 0f)
        {
            transicaoAtual = StartCoroutine(
                AnimarTroca(novaImagem, novoNome)
            );
        }
        else
        {
            AplicarVisual(novaImagem, novoNome);
            IniciarBrilho();
        }
    }

    private IEnumerator AnimarTroca(Sprite novaImagem, string novoNome)
    {
        float metadeDuracao = duracaoTransicao / 2f;
        float alphaInicial = canvasGroupImagem.alpha;
        float tempo = 0f;

        // Desaparece a imagem antiga
        while (tempo < metadeDuracao)
        {
            tempo += Time.unscaledDeltaTime;
            float progresso = Mathf.Clamp01(tempo / metadeDuracao);

            canvasGroupImagem.alpha = Mathf.Lerp(
                alphaInicial, 0f, progresso
            );

            yield return null;
        }

        canvasGroupImagem.alpha = 0f;

        // Troca a imagem e o nome
        AplicarVisual(novaImagem, novoNome);

        // Inicia o brilho na nova imagem
        IniciarBrilho();

        // Faz a nova imagem aparecer
        tempo = 0f;

        while (tempo < metadeDuracao)
        {
            tempo += Time.unscaledDeltaTime;
            float progresso = Mathf.Clamp01(tempo / metadeDuracao);

            canvasGroupImagem.alpha = progresso;

            yield return null;
        }

        canvasGroupImagem.alpha = 1f;
        transicaoAtual = null;
    }

    private void AplicarVisual(Sprite novaImagem, string novoNome)
    {
        imagemPrincipal.sprite = novaImagem;
        imagemPrincipal.preserveAspect = true;

        if (nomeDeck != null)
        {
            nomeDeck.text = novoNome;
        }
    }

    public void MostrarDeck()
    {
        if (imagemPrincipal == null || imagemDeck == null)
        {
            Debug.LogWarning(
                "Configure a imagem principal e a arte do deck!"
            );
            return;
        }

        if (transicaoAtual != null)
        {
            StopCoroutine(transicaoAtual);
            transicaoAtual = null;
        }

        if (brilhoAtual != null)
        {
            StopCoroutine(brilhoAtual);
            brilhoAtual = null;
        }

        AplicarVisual(imagemDeck, nomeOriginalDeck);

        if (canvasGroupImagem != null)
        {
            canvasGroupImagem.alpha = 1f;
        }

        EsconderBrilho();
        gatoSelecionado = -1;
    }

    private void IniciarBrilho()
    {
        if (brilhoMagico == null || duracaoBrilho <= 0f)
            return;

        brilhoAtual = StartCoroutine(AnimarBrilho());
    }

    private IEnumerator AnimarBrilho()
    {
        float tempo = 0f;

        while (tempo < duracaoBrilho)
        {
            tempo += Time.unscaledDeltaTime;
            float progresso = Mathf.Clamp01(tempo / duracaoBrilho);

            // Brilho forte no inicio, desaparecendo aos poucos
            float alpha = intensidadeBrilho * (1f - progresso);

            Color cor = brilhoMagico.color;
            cor.a = alpha;
            brilhoMagico.color = cor;

            yield return null;
        }

        EsconderBrilho();
        brilhoAtual = null;
    }

    private void EsconderBrilho()
    {
        if (brilhoMagico == null)
            return;

        Color cor = brilhoMagico.color;
        cor.a = 0f;
        brilhoMagico.color = cor;
    }

    private void TocarSomSelecao()
    {
        if (audioSelecao != null && audioSelecao.clip != null)
        {
            audioSelecao.PlayOneShot(audioSelecao.clip);
        }
    }
}
