using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class GerenciadorMusica : MonoBehaviour
{
    private static GerenciadorMusica instancia;

    private void Awake()
    {
        if (instancia != null && instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        instancia = this;

        DontDestroyOnLoad(gameObject);
    }
}