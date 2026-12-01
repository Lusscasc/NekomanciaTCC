
using UnityEngine;

public class SelecaoDeckUI : MonoBehaviour
{
    [Header("Indicadores visuais")]
    public GameObject indicadorCulto;
    public GameObject indicadorOrdem;

    void Start()
    {
        AtualizarIndicadores();
    }

    public void SelecionarCulto()
    {
        if (SelecaoDeckManager.Instance == null)
        {
            Debug.LogWarning("SelecaoDeckManager nao encontrado!");
            return;
        }

        SelecaoDeckManager.Instance.SelecionarCulto();
        AtualizarIndicadores();
    }

    public void SelecionarOrdem()
    {
        if (SelecaoDeckManager.Instance == null)
        {
            Debug.LogWarning("SelecaoDeckManager nao encontrado!");
            return;
        }

        SelecaoDeckManager.Instance.SelecionarOrdem();
        AtualizarIndicadores();
    }

    public void AtualizarIndicadores()
    {
        if (SelecaoDeckManager.Instance == null)
        {
            Debug.LogWarning(
                "Abra o jogo pela cena MainMenu para carregar o gerenciador."
            );
            return;
        }

        var manager = SelecaoDeckManager.Instance;

        if (indicadorCulto != null)
        {
            indicadorCulto.SetActive(
                manager.deckSelecionado == manager.deckCulto
            );
        }

        if (indicadorOrdem != null)
        {
            indicadorOrdem.SetActive(
                manager.deckSelecionado == manager.deckOrdem
            );
        }
    }
}
