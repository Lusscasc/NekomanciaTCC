
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Nekomancia.Core;

public class BarraVidaUI : MonoBehaviour
{
    [Header("Preenchimento")]
    public Image preenchimentoVida;

    [Header("Texto da Vida")]
    public TMP_Text textoVida;

    [Header("Animacao")]
    public float velocidade = 3f;

    private CardInstance gatoAtual;
    private CanvasGroup grupo;

    private void Awake()
    {
        grupo = GetComponent<CanvasGroup>();

        if (grupo == null)
            grupo = gameObject.AddComponent<CanvasGroup>();

        grupo.alpha = 0f;
        grupo.interactable = false;
        grupo.blocksRaycasts = false;
    }

    public void ConfigurarGato(CardInstance gato)
    {
        gatoAtual = gato;

        if (preenchimentoVida != null && gatoAtual != null)
        {
            preenchimentoVida.fillAmount =
                CalcularPorcentagem();
        }

        AtualizarTexto();

        grupo.alpha =
            gatoAtual != null && gatoAtual.EstaViva
            ? 1f : 0f;
    }

    private void Update()
    {
        if (grupo == null)
            return;

        if (gatoAtual == null || !gatoAtual.EstaViva)
        {
            grupo.alpha = 0f;
            return;
        }

        grupo.alpha = 1f;

        if (preenchimentoVida != null)
        {
            preenchimentoVida.fillAmount =
                Mathf.MoveTowards(
                    preenchimentoVida.fillAmount,
                    CalcularPorcentagem(),
                    velocidade * Time.deltaTime
                );
        }

        AtualizarTexto();
    }

    private void AtualizarTexto()
    {
        if (textoVida == null)
            return;

        if (gatoAtual == null || gatoAtual.dados == null)
        {
            textoVida.text = "";
            return;
        }

        textoVida.text =
            gatoAtual.hpAtual.ToString() +
            " / " +
            gatoAtual.dados.hp.ToString();
    }

    private float CalcularPorcentagem()
    {
        if (gatoAtual == null ||
            gatoAtual.dados == null ||
            gatoAtual.dados.hp <= 0)
        {
            return 0f;
        }

        return Mathf.Clamp01(
            (float)gatoAtual.hpAtual /
            gatoAtual.dados.hp
        );
    }
}
