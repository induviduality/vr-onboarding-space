using UnityEngine;
using UnityEngine.UI;

public class CarouselController : MonoBehaviour
{
    public RectTransform contentPanel; // The content panel of the scroll view
    public float swipeSpeed = 10f; // Speed of the swipe
    private Vector2 currentPosition;

    void Start()
    {
        currentPosition = contentPanel.anchoredPosition;
    }

    public void MoveToNextItem()
    {
        // Calculate the new position for the next item
        Vector2 newPosition = currentPosition + new Vector2(swipeSpeed, 0);
        // Update the content panel's position
        contentPanel.anchoredPosition = newPosition;
        // Update the current position
        currentPosition = newPosition;
    }

    public void MoveToPreviousItem()
    {
        // Calculate the new position for the previous item
        Vector2 newPosition = currentPosition - new Vector2(swipeSpeed, 0);
        // Update the content panel's position
        contentPanel.anchoredPosition = newPosition;
        // Update the current position
        currentPosition = newPosition;
    }
}
