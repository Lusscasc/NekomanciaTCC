
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using Nekomancia.Core;

public class CartaMaoHover : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler,
    IPointerClickHandler
{
    [Header("Animacao da carta")]
    public float alturaHover = 100f;
    public float velocidade = 12f;

    [Header("Carta selecionada")]
    public float escalaSelecionada = 2.2f;
    public Vector2 posicaoCentral = new Vector2(0, 100);

    [Header("Imagem da carta")]
    public Image imagemArte;

    [Header("Gerenciador")]
    public GerenciadorSelecaoCartas gerenciador;

    public CardInstance CartaReal { get; private set; }

    private RectTransform rectTransform;

    private Vector2 posicaoOriginal;
    private Vector2 posicaoDestino;

    private Vector3 escalaOriginal;
    private Vector3 escalaDestino;

    private Transform paiOriginal;
    private int indiceOriginal;
    private Canvas canvasPrincipal;

    private bool selecionada;

    public bool EstaSelecionada => selecionada;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();

        posicaoOriginal = rectTransform.anchoredPosition;
        posicaoDestino = posicaoOriginal;

        escalaOriginal = rectTransform.localScale;
        escalaDestino = escalaOriginal;

        paiOriginal = transform.parent;
        indiceOriginal = transform.GetSiblingIndex();

        canvasPrincipal = GetComponentInParent<Canvas>().rootCanvas;
    }

    void Update()
    {
        rectTransform.anchoredPosition = Vector2.Lerp(
            rectTransform.anchoredPosition,
            posicaoDestino,
            Time.deltaTime * velocidade
        );

        rectTransform.localScale = Vector3.Lerp(
            rectTransform.localScale,
            escalaDestino,
            Time.deltaTime * velocidade
        );
    }

    public void DefinirCartaReal(CardInstance carta)
    {
        CartaReal = carta;

        if (imagemArte != null && carta != null &&
            carta.dados != null)
        {
            imagemArte.sprite = carta.dados.arte;
            imagemArte.enabled = carta.dados.arte != null;
        }
    }

    public void DefinirPosicaoInicial(Vector2 novaPosicao)
    {
        posicaoOriginal = novaPosicao;
        posicaoDestino = novaPosicao;

        rectTransform.anchoredPosition = novaPosicao;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!selecionada)
        {
            posicaoDestino = posicaoOriginal + Vector2.up * alturaHover;
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (!selecionada)
        {
            posicaoDestino = posicaoOriginal;
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (selecionada)
            CancelarSelecao();
        else
            SelecionarCarta();
    }

    private void SelecionarCarta()
    {
        if (gerenciador == null)
        {
            Debug.LogWarning("Gerenciador de selecao nao configurado!");
            return;
        }

        gerenciador.SelecionarCarta(this);

        selecionada = true;

        Vector3 posicaoMundo = rectTransform.position;

        transform.SetParent(canvasPrincipal.transform, true);
        rectTransform.position = posicaoMundo;
        transform.SetAsLastSibling();

        Vector3 centroMundo =
            canvasPrincipal.transform.TransformPoint(posicaoCentral);

        posicaoDestino =
            rectTransform.parent.InverseTransformPoint(centroMundo);

        escalaDestino = escalaOriginal * escalaSelecionada;
    }

    private void CancelarSelecao()
    {
        selecionada = false;

        Vector3 posicaoMundo = rectTransform.position;

        transform.SetParent(paiOriginal, true);
        rectTransform.position = posicaoMundo;
        transform.SetSiblingIndex(indiceOriginal);

        posicaoDestino = posicaoOriginal;
        escalaDestino = escalaOriginal;

        if (gerenciador != null)
        {
            gerenciador.RemoverSelecao(this);
        }
    }

    public void CancelarSelecaoExterna()
    {
        if (selecionada)
        {
            CancelarSelecao();
        }
    }

    public void FinalizarInvocacao()
    {
        if (selecionada)
        {
            CancelarSelecao();
        }

        gameObject.SetActive(false);
    }
}
