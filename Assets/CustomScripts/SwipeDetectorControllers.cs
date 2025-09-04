using UnityEngine;
public class SwipeDetector : MonoBehaviour
{
    public CarouselController carouselController;
    public float swipeThreshold = 0.5f;
    private Vector2 touchStartPosition;
    private bool isSwiping = false;

    void Update()
    {
        // Check for swipe gestures from both controllers
        if (OVRInput.GetDown(OVRInput.Button.PrimaryIndexTrigger, OVRInput.Controller.RTouch) ||
            OVRInput.GetDown(OVRInput.Button.PrimaryIndexTrigger, OVRInput.Controller.LTouch))
        {
            touchStartPosition = OVRInput.GetLocalControllerPosition(OVRInput.Controller.RTouch);
            isSwiping = true;
        }

        if (isSwiping)
        {
            // Check for swipe gestures from both controllers
            if (OVRInput.Get(OVRInput.Button.PrimaryIndexTrigger, OVRInput.Controller.RTouch) ||
                OVRInput.Get(OVRInput.Button.PrimaryIndexTrigger, OVRInput.Controller.LTouch))
            {
                Vector2 currentPosition = OVRInput.GetLocalControllerPosition(OVRInput.Controller.RTouch);
                float swipeDistance = currentPosition.x - touchStartPosition.x;

                if (Mathf.Abs(swipeDistance) > swipeThreshold)
                {
                    // Determine swipe direction
                    if (swipeDistance > 0)
                    {
                        // Swipe right
                        carouselController.MoveToNextItem();
                    }
                    else
                    {
                        // Swipe left
                        carouselController.MoveToPreviousItem();
                    }

                    isSwiping = false;
                }
            }
        }

        if (OVRInput.GetUp(OVRInput.Button.PrimaryIndexTrigger, OVRInput.Controller.RTouch) ||
            OVRInput.GetUp(OVRInput.Button.PrimaryIndexTrigger, OVRInput.Controller.LTouch))
        {
            isSwiping = false;
        }
    }
}
