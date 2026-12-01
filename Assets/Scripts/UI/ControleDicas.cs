using UnityEngine;
using TMPro;

public class ControleDicas : MonoBehaviour
{
    [SerializeField] private TMP_Text textoBotao;

    private bool dicasAtivadas;

    private void Start()
    {
        dicasAtivadas = PlayerPrefs.GetInt("DicasAtivadas", 1) == 1;

        AtualizarVisual();
    }

    public void AlternarDicas()
    {
        dicasAtivadas = !dicasAtivadas;

        PlayerPrefs.SetInt("DicasAtivadas", dicasAtivadas ? 1 : 0);
        PlayerPrefs.Save();

        AtualizarVisual();
    }

    private void AtualizarVisual()
    {
        if (textoBotao != null)
        {
            textoBotao.text = dicasAtivadas ? "ON" : "OFF";
        }
    }
}