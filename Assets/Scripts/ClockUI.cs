using UnityEngine;
using TMPro;

public class ClockUI : MonoBehaviour
{
    public TextMeshProUGUI clockText;
    private DayNightCycle cycle;

    void Start()
    {
        cycle = FindAnyObjectByType<DayNightCycle>();
    }

    void Update()
    {
        if (cycle != null)
            clockText.text = cycle.GetFormattedTime();
    }
}

