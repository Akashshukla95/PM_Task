using UnityEngine;

public class SpectrumParticles : MonoBehaviour
{
    public SpectrumController controller;

    private ParticleSystem ps;
    private ParticleSystem.MainModule main;
    private ParticleSystem.EmissionModule emission;
    private ParticleSystem.NoiseModule noise;
    private ParticleSystem.VelocityOverLifetimeModule velocity;

    void Start()
    {
        ps = GetComponent<ParticleSystem>();
        main = ps.main;
        emission = ps.emission;
        noise = ps.noise;
        velocity = ps.velocityOverLifetime;

        noise.enabled = true;
        velocity.enabled = true;
    }

    void Update()
    {
        main.startColor = controller.CurrentColor;

        emission.rateOverTime = Mathf.Lerp(20f, 250f, controller.intensity);

        main.startSize = Mathf.Lerp(0.12f, 0.45f, controller.intensity);

        noise.strength = Mathf.Lerp(0.1f, 0.6f, controller.intensity);
        noise.frequency = 0.2f;

        velocity.radial = Mathf.Lerp(0.05f, 0.3f, controller.intensity);
    }
}
