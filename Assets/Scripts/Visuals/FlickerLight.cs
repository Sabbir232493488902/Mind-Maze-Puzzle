using UnityEngine;

// Gives a torch or fire light a soft, natural flicker.
[RequireComponent(typeof(Light))]
public class FlickerLight : MonoBehaviour
{
    [Range(0f, 1f)] public float amount = 0.25f;
    public float speed = 6f;

    private Light targetLight;
    private float baseIntensity;
    private float seed;

    void Awake()
    {
        targetLight = GetComponent<Light>();
        baseIntensity = targetLight.intensity;
        seed = Random.value * 100f;
    }

    void Update()
    {
        float noise = Mathf.PerlinNoise(seed, Time.time * speed);
        targetLight.intensity = baseIntensity * (1f - amount + 2f * amount * noise);
    }
}
