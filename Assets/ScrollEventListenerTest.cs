using UnityEngine;
using UnityEngine.UI;
using TMPro; // Add this line to use TextMeshPro

public class ScrollDirectionDetector : MonoBehaviour
{
    ScrollRect scrollRect;
    Vector2 lastScrollPosition;
    public TextMeshProUGUI directionText; // Reference to the TMP object

    void Start()
    {
        scrollRect = GetComponent<ScrollRect>();
        scrollRect.onValueChanged.AddListener(OnScrollValueChanged);
        lastScrollPosition = scrollRect.normalizedPosition;
    }

    void OnScrollValueChanged(Vector2 value)
    {
        string directionText = "";
        if (value.x > lastScrollPosition.x)
        {
            directionText = "Dragging to the right";
        }
        else if (value.x < lastScrollPosition.x)
        {
            directionText = "Dragging to the left";
        }

        // Append the position information
        directionText += $" (Position: {value.x:F2})";

        // Update the TMP object's text
        this.directionText.text = directionText;

        lastScrollPosition = value;
    }
}
