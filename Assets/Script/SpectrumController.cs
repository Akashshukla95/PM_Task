using UnityEngine;

public class SpectrumController : MonoBehaviour
{
    [Header("Wavelength Settings")]
    public float minWavelength = 400f;
    public float maxWavelength = 700f;
    public float dragSensitivity = 100f;

    [Header("Current Values")]
    public float wavelength = 550f;   // default green
    [Range(0f, 1f)]
    public float intensity = 0.7f;

    public Color CurrentColor { get; private set; }

    void Update()
    {
        HandleInput();
        UpdateColor();
    }

        void HandleInput()
    {
        if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Moved)
            {
                wavelength += touch.deltaPosition.y * dragSensitivity * 0.01f;
                wavelength = Mathf.Clamp(wavelength, minWavelength, maxWavelength);
            }
        }
    }


    void UpdateColor()
    {
        float normalized = Mathf.InverseLerp(minWavelength, maxWavelength, wavelength);
        CurrentColor = Color.Lerp(CurrentColor,Color.HSVToRGB(1f - normalized, 1f, intensity),Time.deltaTime * 6f);
    }

    public void SetIntensity(float value)
    {
        intensity = value;
    }
}
