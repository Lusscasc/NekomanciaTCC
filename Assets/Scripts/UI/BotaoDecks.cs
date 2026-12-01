
using UnityEngine;
using UnityEngine.SceneManagement;

public class BotaoDecks : MonoBehaviour
{
    public void AbrirDecks()
    {
        SceneManager.LoadScene("MeusDecks");
    }
}
