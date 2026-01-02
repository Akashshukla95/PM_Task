using UnityEngine;

public class SpectrumAudioController : MonoBehaviour
{
    public SpectrumController controller;
    public AudioSource audioSource;

    [Header("Pitch Mapping")]
    public float minPitch = 0.6f;
    public float maxPitch = 1.4f;

    [Header("Volume Mapping")]
    public float minVolume = 0.1f;
    public float maxVolume = 0.5f;

    void Update()
    {
        float normalized = Mathf.InverseLerp(
            controller.minWavelength,
            controller.maxWavelength,
            controller.wavelength
        );

        // Higher energy (shorter wavelength) = higher pitch
        audioSource.pitch = Mathf.Lerp(maxPitch, minPitch, normalized);

        // Intensity controls volume
        audioSource.volume = Mathf.Lerp(
            minVolume,
            maxVolume,
            controller.intensity
        );
    }
}
