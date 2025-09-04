using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using OVR;

public class FadeInCanvas : MonoBehaviour
{
    public float fadeInTime = 1f; // Time in seconds for the fade-in effect
    public CanvasGroup canvasGroup;

    private bool inView = false;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ToggleFade()
    {
        if (inView) {
            StartCoroutine(FadeOut());
        } else {
            StartCoroutine(FadeIn());
        }
    }

    IEnumerator FadeIn()
    {
        inView = true;
        float elapsedTime = 0;

        while (elapsedTime < fadeInTime)
        {
            // Calculate the new alpha value
            float newAlpha = Mathf.Lerp(0, 1, elapsedTime / fadeInTime);
            canvasGroup.alpha = newAlpha;
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // Ensure the final alpha is set to 1 (fully opaque)
        canvasGroup.alpha = 1;
    }

    IEnumerator FadeOut()
    {
        inView = false;
        float elapsedTime = 0;

        while (elapsedTime < fadeInTime)
        {
            // Calculate the new alpha value
            float newAlpha = Mathf.Lerp(1, 0, elapsedTime / fadeInTime);
            canvasGroup.alpha = newAlpha;
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // Ensure the final alpha is set to 0 (fully transparent)
        canvasGroup.alpha = 0;
    }
}