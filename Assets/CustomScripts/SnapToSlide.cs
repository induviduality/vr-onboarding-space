using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SnapToSlide : MonoBehaviour
{

    public ScrollRect scrollRect;
    public RectTransform contentPanel;
    public RectTransform sampleListItem;
    public HorizontalLayoutGroup layoutGroup;
    
    public float snapForce;
    float snapSpeed;
    bool isSnapped;

    // Start is called before the first frame update
    void Start()
    {
        isSnapped = false;
    }

    // Update is called once per frame
    void Update()
    {
        int currentSlide = Mathf.RoundToInt(0 - contentPanel.localPosition.x / (sampleListItem.rect.width + layoutGroup.spacing));

        if (scrollRect.velocity.magnitude < 200 && !isSnapped) {
            scrollRect.velocity = Vector2.zero;
            snapSpeed += snapForce * Time.deltaTime;
            contentPanel.localPosition = new Vector3(
                Mathf.MoveTowards(contentPanel.localPosition.x, 0 - (currentSlide * (sampleListItem.rect.width + layoutGroup.spacing)), snapSpeed), 
                contentPanel.localPosition.y, 
                contentPanel.localPosition.z);

            if (contentPanel.localPosition.x == 0 - (currentSlide * (sampleListItem.rect.width + layoutGroup.spacing))) 
            {
                isSnapped = true;
            }
        }
    }
}
