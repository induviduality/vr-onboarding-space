using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;
using System.Collections.Generic;

public class ScrollNormalized : MonoBehaviour
{
    public ScrollRect scrollView;
    public Button previousButton;
    public Button nextButton;
    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void NextSlide()
    {
        if (scrollView.horizontalNormalizedPosition < 1.0f) {
            scrollView.horizontalNormalizedPosition += 0.1f;
        } else {
            nextButton.interactable = false;
        }
    }

    public void PreviousSlide() {
        if (scrollView.horizontalNormalizedPosition > 0.0f) {
            scrollView.horizontalNormalizedPosition -= 0.1f;
        } else {
            previousButton.interactable = false;
        }
    }
}
