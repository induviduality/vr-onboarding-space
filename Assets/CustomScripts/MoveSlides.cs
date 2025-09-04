using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Reflection;
using TMPro;

public class MoveSlides : MonoBehaviour
{
    public int numberOfSlides;
    public ScrollRect scrollView;
    public GameObject viewport;
    public GameObject contentPanel;
    public int spacing;

    public TMPro.TextMeshProUGUI text;
    public float speed = 5f;
    public GameObject sampleSlide;
    private float slideWidth;
    private int currentSlide = 1;
    private float scrollIncrement;
    public float duration = 0.75f;
 
    // Start is called before the first frame update
    void Start()
    {
        scrollView.horizontalNormalizedPosition = 0.0f;
        scrollIncrement = 0.1f;
        spacing = 20;

        
        LayoutElement sampleSlideLayoutElement = sampleSlide.GetComponent<LayoutElement>();
        slideWidth = sampleSlideLayoutElement.preferredWidth;

        // RectTransform contentPanelRectTransform = contentPanel.GetComponent<RectTransform>();

        // // RectTransform viewportRect = viewport.GetComponent<RectTransform>();
        // // scrollIncrement = contentPanel.rect.width / sampleSlide.rect.width;
        text.text =  "length of sampleSlide: " + scrollIncrement + "\n"
        + "total: " + scrollIncrement * numberOfSlides;
    }

    // Update is called once per frame
    void Update()
    {
        // text.text = "horizontal: " + scrollView.horizontalNormalizedPosition;
        if (scrollView.horizontalNormalizedPosition < 0.0f)
        {
            scrollView.horizontalNormalizedPosition = 0.0f;
            text.text = "horizontal: " + scrollView.horizontalNormalizedPosition;
        }
    }

    public void nextSlide()
    {
        if (currentSlide < numberOfSlides - 1)
        {
            float targetPosition = scrollView.horizontalNormalizedPosition + scrollIncrement;

            // // Ensure the target position is within the valid range (0 to 1)
            // targetPosition = Mathf.Clamp01(targetPosition);
            text.text = "Next Slide clicked: target position now: " + targetPosition;

            StartCoroutine(ScrollToPosition(targetPosition, duration));

            // Increment the current slide index
            currentSlide++;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        text.text = text.text + "----- \n OnEndDrag called";
    }
    public void previousSlide()
    {
        if (currentSlide > 0)
        {
            float targetPosition = scrollView.horizontalNormalizedPosition - scrollIncrement;

            // // Ensure the target position is within the valid range (0 to 1)
            // targetPosition = Mathf.Clamp01(targetPosition);
            text.text = "Previous Slide clicked: target position now: " + targetPosition;

            StartCoroutine(ScrollToPosition(targetPosition, duration));

            // Decrement the current slide index
            currentSlide--;
        } else {
            // play sound
        }
    }

    IEnumerator ScrollToPosition(float targetPosition, float duration)
    {
        float startPosition = scrollView.horizontalNormalizedPosition;
        float elapsedTime = 0;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float newPosition = Mathf.Lerp(startPosition, targetPosition, elapsedTime / duration);
            scrollView.horizontalNormalizedPosition = newPosition;
            yield return null;
        }

        scrollView.horizontalNormalizedPosition = targetPosition;
    }

    // IEnumerator ScrollToPosition(float targetPosition, float duration)
    // {
    //     float startPosition = scrollView.horizontalNormalizedPosition;
    //     float elapsedTime = 0;

    //     while (elapsedTime < duration)
    //     {
    //         elapsedTime += Time.deltaTime;
    //         float t = elapsedTime / duration; // Normalize elapsed time
    //         float easedT = (Mathf.Sin(t * Mathf.PI * 0.5f) + 1) * 0.5f; // Use sine function for easing
    //         float newPosition = Mathf.Lerp(startPosition, targetPosition, easedT);
    //         scrollView.horizontalNormalizedPosition = newPosition;
    //         yield return null;
    //     }

    //     scrollView.horizontalNormalizedPosition = targetPosition; // Ensure the final position is exactly the target
    // }
}
