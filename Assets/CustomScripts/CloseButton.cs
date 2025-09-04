using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class CloseButton : MonoBehaviour
{

    public GameObject closeButton;

    private bool setAlready = false;
    public GameObject[] movementStopFlags;
    public void Start() {

    }

    bool AllActive() {
        for (int i = 0; i < movementStopFlags.Length; i++) {
            if (!movementStopFlags[i].activeSelf) {
                return false;
            }
        }
        return true;
    }
    public void Update() {
        if (!setAlready && AllActive()) {
            WaitForSeconds wait = new WaitForSeconds(1f);
            closeButton.SetActive(true);
            setAlready = true;
        }
    }

}
