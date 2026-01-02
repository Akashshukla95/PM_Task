using UnityEngine;
using UnityEngine.UI;

public class IntensitySlider : MonoBehaviour
{
    public SpectrumController controller;
    private Slider slider;

    void Start()
    {
        slider = GetComponent<Slider>();
        slider.onValueChanged.AddListener(controller.SetIntensity);
    }
}
