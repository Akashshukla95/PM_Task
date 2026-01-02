using UnityEngine;

public class SpectrumLight : MonoBehaviour
{
    public SpectrumController controller;
    private Light spectrumLight;

    void Start()
    {
        spectrumLight = GetComponent<Light>();
    }

    void Update()
    {
        spectrumLight.color = controller.CurrentColor;
        spectrumLight.intensity = Mathf.Lerp(1f, 8f, controller.intensity);
    }
}
