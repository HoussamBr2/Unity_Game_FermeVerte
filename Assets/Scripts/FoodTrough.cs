using UnityEngine;

public class FoodTrough : MonoBehaviour
{
    public static FoodTrough Instance { get; private set; }

    private void Awake()
    {
        
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }
}
