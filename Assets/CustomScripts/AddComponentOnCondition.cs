using System.Collections;
using UnityEngine;

public class AddComponentOnCondition : MonoBehaviour
{
    public GameObject stopFlag; // The GameObject to check for the condition
    public MonoBehaviour componentToAdd; // The component to add

    void Start()
    {
        // Start the coroutine to wait for the condition
        StartCoroutine(WaitForConditionAndAddComponent());
    }

    IEnumerator WaitForConditionAndAddComponent()
    {
        // Wait until the condition is met
        while (!stopFlag.activeSelf)
        {
            yield return null; // Wait for the next frame
        }

        // Once the condition is met, add the component
        if (stopFlag.activeSelf)
        {
            // Instantiate the component and add it to the GameObject
            MonoBehaviour newComponent = gameObject.AddComponent(componentToAdd.GetType()) as MonoBehaviour;
            // Optionally, initialize the new component here
        }
    }
}
