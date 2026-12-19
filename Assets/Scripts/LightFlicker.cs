using UnityEngine;

public class LightFlicker : MonoBehaviour
{
    public float baseIntensity = 2f;
    public float flickerAmount = 0.5f;
    public float flickerSpeed = 3f;

    private Light fireLight;

    void Start()
    {
        fireLight = GetComponent<Light>();
    }

    void Update()
    {
        float noise = Mathf.PerlinNoise(Time.time * flickerSpeed, 0f);
        fireLight.intensity = baseIntensity + (noise - 0.5f) * 2f * flickerAmount;
    }
}