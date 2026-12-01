
using UnityEngine;
using UnityEngine.EventSystems;

public class AnimacaoBotaoGato : MonoBehaviour,
    IPointerDownHandler, IPointerUpHandler,
    IPointerExitHandler
{
    [Header("Animacao de pressao")]
    [SerializeField] private float escalaPressionada = 0.92f;
    [SerializeField] private float velocidade = 18f;

    private RectTransform rectTransform;
    private Vector3 escalaOriginal;
    private bool pressionado;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        escalaOriginal = rectTransform.localScale;
    }

    private void Update()
    {
        Vector3 escalaDestino = pressionado
            ? escalaOriginal * escalaPressionada
            : escalaOriginal;

        rectTransform.localScale = Vector3.Lerp(
            rectTransform.localScale,
            escalaDestino,
            Time.unscaledDeltaTime * velocidade
        );
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        pressionado = true;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        pressionado = false;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        pressionado = false;
    }

    private void OnDisable()
    {
        pressionado = false;

        if (rectTransform != null)
        {
            rectTransform.localScale = escalaOriginal;
        }
    }
}
