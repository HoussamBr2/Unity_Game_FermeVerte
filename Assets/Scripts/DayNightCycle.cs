using UnityEngine;
using UnityEngine.Rendering.Universal;

public class DayNightCycle : MonoBehaviour
{
    [Header("Cycle Settings")]
    [Tooltip("Total time (seconds) for one full day/night cycle.")]
    public float cycleDuration = 120f;

    [Header("Light Color Presets")]
    public Color dayColor = Color.white;
    public Color nightColor = new Color(0.03f, 0.05f, 0.15f, 1f); //couleur filtre (mask) au dessus pour donner l'effet de nuit

    [Header("Simulation Controls")]
    public bool isTimePaused = false;

    private Light2D globalLight;
    private float currentTime = 0f;      
    public bool IsNightTime { get; private set; } = false;

    [HideInInspector]
    public bool sliderOverride = false; 

    void Start()
    {
        globalLight = GetComponent<Light2D>();
        if (globalLight == null)
        {
            Debug.LogError("DayNightCycle requires a Light2D component.");
            enabled = false;
            return;
        }

        
        currentTime = cycleDuration * 0.25f;
        UpdateLighting(currentTime / cycleDuration);
    }

    void Update()
    {
        if (sliderOverride)
            return; 

        if (!isTimePaused)
        {
            currentTime += Time.deltaTime;
            if (currentTime >= cycleDuration)
                currentTime = 0f;
        }

        float normalized = currentTime / cycleDuration;
        UpdateLighting(normalized);
    }

    
    private void UpdateLighting(float normalizedTime)
    {
        
        float cycle = Mathf.Cos(normalizedTime * 2f * Mathf.PI) * -0.5f + 0.5f;

        
        globalLight.color = Color.Lerp(nightColor, dayColor, cycle);
        globalLight.intensity = Mathf.Lerp(0.1f, 1f, cycle);

        IsNightTime = (normalizedTime < 0.15f || normalizedTime > 0.85f);
    }

   
    public string GetFormattedTime()
    {
        float normalized = currentTime / cycleDuration;
        float hours24 = normalized * 24f;

        int hour = Mathf.FloorToInt(hours24);
        int minute = Mathf.FloorToInt((hours24 - hour) * 60f);

        return $"{hour:00}:{minute:00}";
    }

    
    public void SetTimePause(bool paused)
    {
        isTimePaused = paused;
        Debug.Log("Time paused = " + paused);
    }

    
    public void SetTimeBySlider(float normalizedTime)
    {
        sliderOverride = true; 

        normalizedTime = Mathf.Clamp01(normalizedTime);
        currentTime = normalizedTime * cycleDuration;

        UpdateLighting(normalizedTime);
    }

   
    public void ReleaseOverride()
    {
        sliderOverride = false;
    }
}
