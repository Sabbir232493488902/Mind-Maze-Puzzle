using UnityEngine;

// Spins the exit portal's energy disc and pulses its light.
public class PortalSpin : MonoBehaviour
{
    public float spinSpeed = 45f;
    public Light pulseLight;
    public float pulseAmount = 0.3f;
    public float pulseSpeed = 2f;

    private float baseIntensity;

    void Start()
    {
        if (pulseLight != null)
            baseIntensity = pulseLight.intensity;
    }

    void Update()
    {
        transform.Rotate(0f, 0f, spinSpeed * Time.deltaTime, Space.Self);

        if (pulseLight != null)
            pulseLight.intensity = baseIntensity * (1f + pulseAmount * Mathf.Sin(Time.time * pulseSpeed));
    }
}
