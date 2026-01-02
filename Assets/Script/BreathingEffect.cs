using UnityEngine;

public class BreathingEffect : MonoBehaviour
{
    public SpectrumController controller;
    void LateUpdate()
    {
        float pulse = Mathf.Sin(Time.time * 2f) * 0.01f;
        Camera.main.transform.position +=
        Camera.main.transform.forward * pulse * controller.intensity;
    }

}
