using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

public class SliderPointerEvents : MonoBehaviour, IPointerUpHandler
{
    public UnityEvent OnPointerUpEvent;

    public void OnPointerUp(PointerEventData eventData)
    {
        OnPointerUpEvent.Invoke();
    }
}
