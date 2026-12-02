using UnityEngine;

public class LightFlicker : MonoBehaviour
{
    private Light lightSource;

    public float minIntensity = 0.2f;
    public float maxIntensity = 1f;

    void Start()
    {
        lightSource = GetComponent<Light>();
    }

    void Update()
    {
        if (lightSource != null)
        {
            lightSource.intensity = Random.Range(minIntensity, maxIntensity);
        }
    }
}