using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Oculus.Interaction;
using TMPro;

public class LogoButtonClick : MonoBehaviour
{
    public GameObject logoButton;
    public GameObject[] otherUIElements;
    public GameObject logoPoked;
    public AudioTrigger wooshSound;
    public AudioTrigger pokeSound;
    public AudioTrigger pokeReleaseSound;

    public float delay = 0.3f;
    public TMPro.TextMeshProUGUI text;

    public void Start() {

    }

    public void Update() {
    
    }

    public void ToggleCanvas()
    {
        logoButton.SetActive(!logoButton.activeSelf);
    }

    public void handleHover()
    {
    }

    public void handleExit()
    {
        pokeReleaseSound.PlayAudio();
    }

    public void handlePress()
    {
        pokeSound.PlayAudio();
        StartCoroutine(SetLogoPokedWithDelay());
        StartCoroutine(PlayWithDelay());
    }

    private IEnumerator SetLogoPokedWithDelay()
    {
        yield return new WaitForSeconds(0.5f);
        logoPoked.SetActive(true);
        for (int i = 0; i < otherUIElements.Length; i++)
        {
            otherUIElements[i].SetActive(false);
        }
    }

    private IEnumerator PlayWithDelay()
    {
        yield return new WaitForSeconds(delay);
        wooshSound.PlayAudio();
    }
}
