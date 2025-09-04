using System.Collections;
using UnityEngine;

public class FadeInMeshObject : MonoBehaviour
{
    public float fadeInTime; // Time in seconds for the fade-in effect
    private Renderer objectRenderer;
    private Color originalColor;

    // Start is called before the first frame update
    void Start()
    {
        objectRenderer = GetComponent<Renderer>();
        originalColor = objectRenderer.material.color;
        objectRenderer.material.color = new Color(originalColor.r, originalColor.g, originalColor.b, 0);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void FadeIn()
    {
        StartCoroutine(FadeInCoroutine());
    }

    IEnumerator FadeInCoroutine()
    {
        float elapsedTime = 0;

        while (elapsedTime < fadeInTime)
        {
            float newAlpha = Mathf.Lerp(0, originalColor.a, elapsedTime / fadeInTime);
            objectRenderer.material.color = new Color(originalColor.r, originalColor.g, originalColor.b, newAlpha);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // Ensure the final alpha is set to the original alpha
        objectRenderer.material.color = originalColor;
    }
}
