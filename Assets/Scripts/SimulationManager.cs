using UnityEngine;

public class SimulationManager : MonoBehaviour
{
    public void FeedAllWaitingAnimals()
    {
        Debug.Log("=== FEED ALL BUTTON CLICKED ===");

        AnimalBehavior[] animals = FindObjectsByType<AnimalBehavior>(FindObjectsSortMode.None);

        Debug.Log("FEED ALL: Found " + animals.Length + " animals in scene.");

        int fed = 0;

        foreach (AnimalBehavior animal in animals)
        {
            Debug.Log("FEED ALL: Checking animal " + animal.name + " in state " + animal.currentState);

            if (animal.currentState == AnimalBehavior.AnimalState.Hungry)
            {
                Debug.Log("FEED ALL: Feeding " + animal.name + " (was Hungry)");
                animal.ForceFeed();
                fed++;
            }
            else if (animal.currentState == AnimalBehavior.AnimalState.Eating)
            {
                Debug.Log("FEED ALL: Refresh eating for " + animal.name);
                animal.ForceFeed();
                fed++;
            }
        }

        Debug.Log("FEED ALL: Done. Total fed = " + fed);
    }






}
