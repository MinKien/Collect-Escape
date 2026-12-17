using UnityEngine;

[RequireComponent(typeof(Light))]
public class FlickerLight : MonoBehaviour
{
    [Range(0f, 1f)] public float amount = 0.4f;
    public float speed = 6f;

    Light lightSource;
    float baseIntensity;
    float seed;

    void Awake()
    {
        lightSource = GetComponent<Light>();
        baseIntensity = lightSource.intensity;
        seed = Random.value * 100f;
    }

    void Update()
    {
        float n = Mathf.PerlinNoise(seed, Time.time * speed);
        lightSource.intensity = baseIntensity * Mathf.Lerp(1f - amount, 1f, n);
    }
}
