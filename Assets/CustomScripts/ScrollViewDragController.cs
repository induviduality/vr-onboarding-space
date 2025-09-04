using UnityEngine;
using UnityEngine.UI;
using OVR;

public class ScrollViewDragController : MonoBehaviour
{
    public ScrollRect scrollRect; // Reference to the ScrollRect component
    public RectTransform contentPanel; // Reference to the content panel of the ScrollRect
    public RectTransform[] slides; // Array of slides (RectTransforms)
    private int currentSlide = 0; // Index of the current slide, starting at 0
    private Vector2 initialDragPosition; // Initial position of the drag
    private Vector2 targetPosition; // Target position for the current slide

    void Start()
    {
        // Ensure there are slides to navigate
        if (slides.Length > 0)
        {
            // Set the initial position to the first slide
            scrollRect.content.anchoredPosition = slides[currentSlide].anchoredPosition;
            // Save the position of the first slide as the target position
            targetPosition = slides[currentSlide].anchoredPosition;
        }
    }

    void Update()
    {
        // Check if the user is dragging using the controller triggers
        if (OVRInput.GetDown(OVRInput.Button.PrimaryIndexTrigger, OVRInput.Controller.RTouch) ||
            OVRInput.GetDown(OVRInput.Button.PrimaryIndexTrigger, OVRInput.Controller.LTouch))
        {
            initialDragPosition = scrollRect.content.anchoredPosition;
        }

        if (OVRInput.GetUp(OVRInput.Button.PrimaryIndexTrigger, OVRInput.Controller.RTouch) ||
            OVRInput.GetUp(OVRInput.Button.PrimaryIndexTrigger, OVRInput.Controller.LTouch))
        {
            // Determine the direction of the drag and move the content to match the position of the current slide
            DetermineDragDirectionAndMove();
        }
    }

    void DetermineDragDirectionAndMove()
    {
        // Calculate the drag direction based on the initial and current positions
        Vector2 dragDirection = scrollRect.content.anchoredPosition - initialDragPosition;

        // Check if the drag was from right to left (assuming a horizontal layout)
        if (dragDirection.x > 0 && currentSlide < slides.Length - 1) // Dragging right
        {
            currentSlide++;
        }
        else if (dragDirection.x < 0 && currentSlide > 0) // Dragging left
        {
            currentSlide--;
        }

        // Calculate the target position for the current slide
        Vector2 newTargetPosition = slides[currentSlide].anchoredPosition;

        // Clamp the target position to ensure it doesn't scroll beyond the content bounds
        newTargetPosition.x = Mathf.Clamp(newTargetPosition.x, 0, scrollRect.content.rect.width - scrollRect.viewport.rect.width);

        // Move the content panel towards the target position
        scrollRect.content.anchoredPosition = Vector2.Lerp(scrollRect.content.anchoredPosition, newTargetPosition, Time.deltaTime * 5f);
    }
}
