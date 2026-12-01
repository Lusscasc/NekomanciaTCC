using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;

public class ControleAudio : MonoBehaviour
{
    [Header("Audio Mixer")]
    public AudioMixer audioMixer;

    [Header("Sliders")]
    public Slider sliderMusica;
    public Slider sliderEfeitos;

    private const string ChaveMusica = "VolumeMusica";
    private const string ChaveEfeitos = "VolumeEfeitos";

    void Start()
    {
        float volumeMusica = PlayerPrefs.GetFloat(ChaveMusica, 0.7f);
        float volumeEfeitos = PlayerPrefs.GetFloat(ChaveEfeitos, 1f);

        // Aplica os volumes salvos.
        AplicarVolume("VolumeMusica", volumeMusica);
        AplicarVolume("VolumeEfeitos", volumeEfeitos);

        // Configura os sliders.
        if (sliderMusica != null)
        {
            sliderMusica.SetValueWithoutNotify(volumeMusica);
            sliderMusica.onValueChanged.AddListener(AlterarVolumeMusica);
        }

        if (sliderEfeitos != null)
        {
            sliderEfeitos.SetValueWithoutNotify(volumeEfeitos);
            sliderEfeitos.onValueChanged.AddListener(AlterarVolumeEfeitos);
        }
    }

    public void AlterarVolumeMusica(float valor)
    {
        AplicarVolume("VolumeMusica", valor);

        PlayerPrefs.SetFloat(ChaveMusica, valor);
        PlayerPrefs.Save();
    }

    public void AlterarVolumeEfeitos(float valor)
    {
        AplicarVolume("VolumeEfeitos", valor);

        PlayerPrefs.SetFloat(ChaveEfeitos, valor);
        PlayerPrefs.Save();
    }

    private void AplicarVolume(string parametro, float valor)
    {
        if (audioMixer == null)
        {
            Debug.LogWarning("Audio Mixer não foi configurado!");
            return;
        }

        // Converte o valor do slider para decibéis.
        float volumeDB = valor <= 0.0001f
            ? -80f
            : Mathf.Log10(valor) * 20f;

        audioMixer.SetFloat(parametro, volumeDB);
    }

    void OnDestroy()
    {
        if (sliderMusica != null)
            sliderMusica.onValueChanged.RemoveListener(AlterarVolumeMusica);

        if (sliderEfeitos != null)
            sliderEfeitos.onValueChanged.RemoveListener(AlterarVolumeEfeitos);
    }
}