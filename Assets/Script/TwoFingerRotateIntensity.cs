using UnityEngine;

public class TwoFingerRotateIntensity : MonoBehaviour
{
    public SpectrumController controller;
    public float rotationSensitivity = 0.005f;

    private float previousAngle;

    void Update()
    {
        if (Input.touchCount == 2)
        {
            Touch t0 = Input.GetTouch(0);
            Touch t1 = Input.GetTouch(1);

            Vector2 prevDir = (t1.position - t1.deltaPosition) -
                              (t0.position - t0.deltaPosition);

            Vector2 currentDir = t1.position - t0.position;

            float angle = Vector2.SignedAngle(prevDir, currentDir);

            controller.intensity += angle * rotationSensitivity;
            controller.intensity = Mathf.Clamp01(controller.intensity);
        }
    }
}
