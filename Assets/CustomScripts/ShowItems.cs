using UnityEngine;
using System.Collections.Generic;

public class ShowItems : MonoBehaviour
{
    public GameObject canvasToShow;
    public List<GameObject> itemsToShow;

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
