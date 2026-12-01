
using UnityEngine;
using UnityEngine.EventSystems;

public class AnimacaoBotao : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler
{
    [Header("Configuracoes da Animacao")]
    public float escalaHover = 1.12f;
    public float velocidade = 10f;

    private Vector3 escalaOriginal;
    private bool mouseEmCima = false;
    private bool animacaoBloqueada = false;

    void Awake()
    {
        escalaOriginal = transform.localScale;
    }

    void Update()
    {
        if (animacaoBloqueada)
            return;

        Vector3 escalaDestino = mouseEmCima
            ? escalaOriginal * escalaHover
            : escalaOriginal;

        transform.localScale = Vector3.Lerp(
            transform.localScale,
            escalaDestino,
            Time.unscaledDeltaTime * velocidade
        );
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!animacaoBloqueada)
            mouseEmCima = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        mouseEmCima = false;
    }

    public void PararAnimacao()
    {
        animacaoBloqueada = true;
        mouseEmCima = false;
        transform.localScale = escalaOriginal;
    }

    public void RetomarAnimacao()
    {
        animacaoBloqueada = false;
        mouseEmCima = false;
        transform.localScale = escalaOriginal;
    }

    void OnDisable()
    {
        mouseEmCima = false;
        animacaoBloqueada = false;
        transform.localScale = escalaOriginal;
    }
}
