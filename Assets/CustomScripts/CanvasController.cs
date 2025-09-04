using UnityEngine;

public class CanvasController : MonoBehaviour
{
    public GameObject canvasToShow;

    public void Start() {

    }

    public void Update() {
        if (OVRInput.GetDown(OVRInput.Button.PrimaryIndexTrigger, OVRInput.Controller.LTouch) ||
            OVRInput.GetDown(OVRInput.Button.PrimaryIndexTrigger, OVRInput.Controller.RTouch))
        {
            ShowCanvas();
        }

    }

    public void ShowCanvas()
    {
        canvasToShow.SetActive(true);
    }

    public void ToggleCanvas()
    {
        canvasToShow.SetActive(!canvasToShow.activeSelf);
    }
}
