using UnityEngine;
using UnityEngine.UI;
public class SwipeControllers : MonoBehaviour
{
    public GameObject scrollbar;
    float scrollPosition = 0;
    float[] positions;

    void Start()
    {

    }

    void Update()
    {
        positions = new float[transform.childCount];
        float distance = 1f / (positions.Length - 1f);
        for (int i = 0; i < positions.Length; i++) {
            positions[i] = distance * i;
        }

        if (OVRInput.GetDown(OVRInput.Button.PrimaryIndexTrigger, OVRInput.Controller.RTouch) ||
            OVRInput.GetDown(OVRInput.Button.PrimaryIndexTrigger, OVRInput.Controller.LTouch)) {
            scrollPosition = scrollbar.GetComponent<Scrollbar>().value;
        } else {
            for (int i = 0; i < positions.Length; i++) {
                if (scrollPosition < positions[i] + (distance / 2) && scrollPosition > positions[i] - (distance / 2)) {
                    scrollbar.GetComponent<Scrollbar>().value = Mathf.Lerp(scrollbar.GetComponent<Scrollbar>().value, positions[i], 0.1f);
                }
            }
        }

        for (int i = 0; i < positions.Length; i++) {
            if (scrollPosition < positions[i] + (distance / 2) && scrollPosition > positions[i] - (distance / 2)) {
                transform.GetChild(i).localScale = Vector2.Lerp(transform.GetChild(i).localScale, new Vector2(1f, 1f), 0.1f);
            }
            for (int a = 0; a < positions.Length; a++) {
                if (a != i) {
                    transform.GetChild(a).localScale = Vector2.Lerp(transform.GetChild(a).localScale, new Vector2(0.8f, 0.8f), 0.1f);
                }
            }
        }
    }
}

// using UnityEngine;

// public class SwipeControllers : MonoBehaviour
// {
//     public GameObject scrollView; // The 3D scroll view object
//     public RectTransform contentPanel; // The content panel of the scroll view
//     private Vector2 currentPosition;
//     private Vector2 targetPosition;
//     private bool isDragging = false;

//     void Start()
//     {
//         // Initialize the target position to the current position of the content panel
//         targetPosition = contentPanel.anchoredPosition;
//     }

//     void Update()
//     {
//         // Check if the primary trigger is pressed on either controller
//         if (OVRInput.GetDown(OVRInput.Button.PrimaryIndexTrigger, OVRInput.Controller.RTouch) ||
//             OVRInput.GetDown(OVRInput.Button.PrimaryIndexTrigger, OVRInput.Controller.LTouch))
//         {
//             // Start dragging
//             isDragging = true;
//             // Store the current position of the content panel
//             currentPosition = contentPanel.anchoredPosition;
//         }

//         if (isDragging)
//         {
//             // Calculate the new position based on the controller's movement
//             Vector2 delta = new Vector2(OVRInput.Get(OVRInput.Axis2D.PrimaryThumbstick).x, 0) * Time.deltaTime;
//             targetPosition = currentPosition + delta;

//             // Update the content panel's position
//             contentPanel.anchoredPosition = targetPosition;
//         }

//         if (OVRInput.GetUp(OVRInput.Button.PrimaryIndexTrigger, OVRInput.Controller.RTouch) ||
//             OVRInput.GetUp(OVRInput.Button.PrimaryIndexTrigger, OVRInput.Controller.LTouch))
//         {
//             // Stop dragging
//             isDragging = false;
//         }
//     }
// }
