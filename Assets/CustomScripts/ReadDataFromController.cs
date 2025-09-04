 using System.Collections;
 using System.Collections.Generic;
 using UnityEngine;
 using Oculus.Interaction;
 using Oculus.Interaction.Input;

 public class ReadData : MonoBehaviour
 {
     OVRInput.Controller leftController = OVRInput.Controller.LTouch;
     OVRInput.Controller rightController = OVRInput.Controller.RTouch;

     private void StartHaptics(Handedness handedness) {
         if (handedness == Handedness.Left && OVRInput.IsControllerConnected(leftController)) {
             OVRInput.SetControllerVibration(0.9f, 0.5f, leftController);
         }
         if (handedness == Handedness.Right && OVRInput.IsControllerConnected(rightController)) {
             OVRInput.SetControllerVibration(0.9f, 0.5f, rightController);
         }
     }

     public void HandlePointerEvent(PointerEvent pointerEvent) {
         HandRef handData = (HandRef)pointerEvent.Data;
         Handedness handedness = handData.Handedness;
         StartHaptics(handedness);
     }
 }