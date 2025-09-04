// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;
// using TMPro;

// public class RobotFloat : MonoBehaviour
// {
//     public GameObject robot;
//     public GameObject movementStopFlag;
//     public TMPro.TextMeshProUGUI text;

//     public void Start() {

//     }

//     public void Update() {
//         if (movementStopFlag.activeSelf) {
//             StartCoroutine(FloatUpAndDown());
//         }
//     }

//     private IEnumerator FloatUpAndDown()
//     {
//         while (true)
//         {
//             // Calculate the new position based on the lerp function
//             // Use Mathf.PingPong to create a smooth oscillation between 0 and 1
//             float t = Mathf.PingPong(Time.time * speed, 1.0f);
//             float newY = Mathf.Lerp(startPosition.y, startPosition.y + height, t);
//             Vector3 newPosition = new Vector3(startPosition.x, newY, startPosition.z);

//             // Update the object's position
//             transform.position = newPosition;
//             startedFloating = true;

//             // Wait for the next frame
//             yield return null;
//         }
//     }
// }

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class RobotFloat : MonoBehaviour
{
    public GameObject robot;
    public GameObject movementStopFlag;
    public TMPro.TextMeshProUGUI text;

    private Vector3 startPosition; // Initial position of the robot
    public float speed = 1.0f; // Speed of the floating motion
    public float height = 1.0f; // Height of the floating motion
    private bool startedFloating = false; // Flag to check if the robot has started floating

    void Update()
    {
        // Check if movementStopFlag is active and the robot has not started floating yet
        if (movementStopFlag.activeSelf && !startedFloating)
        {
            // Store the initial position of the robot
            startPosition = robot.transform.position;

            // Start the coroutine to make the robot float
            StartCoroutine(FloatUpAndDown());

            // Set the flag to true to indicate that the robot has started floating
            startedFloating = true;
        }
    }

    private IEnumerator FloatUpAndDown()
    {
        while (true)
        {
            // Calculate the new position based on the lerp function
            // Use Mathf.PingPong to create a smooth oscillation between 0 and 1
            float t = Mathf.PingPong(Time.time * speed, 1.0f);
            float newY = Mathf.Lerp(startPosition.y, startPosition.y + height, t);
            Vector3 newPosition = new Vector3(startPosition.x, newY, startPosition.z);

            // Update the robot's position
            robot.transform.position = newPosition;

            // Wait for the next frame
            yield return null;
        }
    }
}
