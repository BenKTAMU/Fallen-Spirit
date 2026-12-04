using UnityEngine;
using UnityEngine.Rendering.Universal; 

public class HelmetLight : MonoBehaviour
{
    public float base_intensity = 0.3f;
    public float multiple_intensity = 0.7f;
    public float frequency = 2f;
    private Light2D light;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        light = GetComponent<Light2D>();
    }

    // Update is called once per frame
    void Update()
    {
        light.pointLightOuterRadius  = base_intensity + multiple_intensity * Mathf.Sin(frequency * Time.fixedTime);
    }
}
