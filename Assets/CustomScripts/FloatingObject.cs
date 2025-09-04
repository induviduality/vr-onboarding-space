using UnityEngine;
using System.Collections;

public class FloatingObject : MonoBehaviour
{
    public GameObject floatingObject; // Reference to the object to float
    public GameObject stopFlag;
    private bool startedFloating = false; // Flag to check if the object has started floating
    public float speed = 1.0f; // Speed of the floating motion
    public float height = 0.1f; // Height of the floating motion
    private Vector3 startPosition; // Starting position of the object

    void Start()
    {

    }

    void Update()
    {
        if (stopFlag.activeSelf)
        {
            if (!startedFloating)
            {
                startPosition = floatingObject.transform.position;
                WaitForSeconds wait = new WaitForSeconds(2f);
                StartCoroutine(FloatUpAndDown());
            } 
        }
    }

    IEnumerator FloatUpAndDown()
    {
        while (true)
        {
            // Calculate the new position based on the lerp function
            // Use Mathf.PingPong to create a smooth oscillation between 0 and 1
            float t = Mathf.PingPong(Time.time * speed, 1.0f);
            float newY = Mathf.Lerp(startPosition.y, startPosition.y + height, t);
            Vector3 newPosition = new Vector3(startPosition.x, newY, startPosition.z);

            // Update the object's position
            transform.position = newPosition;
            startedFloating = true;

            // Wait for the next frame
            yield return null;
        }
    }
}
