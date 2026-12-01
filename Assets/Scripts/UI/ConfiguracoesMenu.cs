using UnityEngine;

public class ConfiguracoesMenu : MonoBehaviour
{
    public GameObject fundoEscuro;

    public void AbrirConfiguracoes()
    {
        fundoEscuro.SetActive(true);
    }

    public void FecharConfiguracoes()
    {
        fundoEscuro.SetActive(false);
    }
}