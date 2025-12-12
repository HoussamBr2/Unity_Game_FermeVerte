using UnityEngine;

public class WeatherManager : MonoBehaviour
{
    [Header("Rain FX")]
    public ParticleSystem rainFX;
    public AudioSource rainSound;

    [Header("Rain Control")]
    public bool IsRaining = false;
    public bool IsHeavyRain = false;

    public float MinWeatherTime = 60f;   
    public float MaxWeatherTime = 180f;  
    private float timer;

    void Start()
    {
        timer = Random.Range(MinWeatherTime, MaxWeatherTime);
        StopRain(); 
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            ToggleWeather();
            timer = Random.Range(MinWeatherTime, MaxWeatherTime);
        }
    }

    void ToggleWeather()
    {
        if (IsRaining)
        {
            StopRain();
        }
        else
        {
            StartRain();
        }
    }

    public void StartRain()
    {
        IsRaining = true;

        var emission = rainFX.emission;
        emission.rateOverTime = IsHeavyRain ? 3500 : 1800; 

        if (!rainFX.isPlaying)
            rainFX.Play();

        rainSound.Play();
        Debug.Log("Weather: RAIN STARTED");
    }

    public void StopRain()
    {
        IsRaining = false;

        var emission = rainFX.emission;
        emission.rateOverTime = 0;  

        rainSound.Stop();
        Debug.Log("Weather: RAIN STOPPED");
    }
}
