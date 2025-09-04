using UnityEngine;
using UnityEngine.EventSystems;

public class CanvasDrag : MonoBehaviour, IDragHandler, IPointerDownHandler, IPointerUpHandler
{
    public RectTransform canvasRectTransform; // Public variable to hold the Canvas RectTransform

    private Vector2 pointerOffset;
    private bool isDragging;

    void Start()
    {
        if (canvasRectTransform == null)
        {
            Debug.LogError("Canvas RectTransform is not assigned!");
            enabled = false; // Disable the script if the Canvas RectTransform is not assigned
            return;
        }

        isDragging = false;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (OVRInput.Get(OVRInput.Button.PrimaryIndexTrigger) && eventData.button == PointerEventData.InputButton.Left)
        {
            pointerOffset = eventData.position - (Vector2)canvasRectTransform.position;
            isDragging = true;
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (isDragging)
        {
            canvasRectTransform.position = eventData.position - pointerOffset;
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            isDragging = false;
        }
    }
}
