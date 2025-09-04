using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using Oculus.Interaction;
using TMPro;

public class PlayAudioWithDelay : MonoBehaviour
{

    public AudioTrigger audioTrigger;    
    public float delay = 0.5f;

    // play audio after delay
    void Start()
    {
        StartCoroutine(PlayWithDelay());
    }

    private IEnumerator PlayWithDelay()
    {
        yield return new WaitForSeconds(delay);
        audioTrigger.PlayAudio();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
