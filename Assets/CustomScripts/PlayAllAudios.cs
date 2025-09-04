using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class PlayAllAudios : MonoBehaviour
{
    public ScrollRect scrollView;

    public TMPro.TextMeshProUGUI textBox;
    public AudioSource[] audioClips;

    public GameObject[] movementStopFlags;

    private bool[] hasPlayed;

    // Start is called before the first frame update
    void Start()
    {
        textBox.text = "Normalized Position: " + scrollView.horizontalNormalizedPosition;
        // for every audio set hasPlayed
        hasPlayed = new bool[audioClips.Length];
        // set everything to false
        for (int i = 0; i < hasPlayed.Length; i++)
        {
            hasPlayed[i] = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        // if all movementStopFlags are active, then play the audio
        bool allActive = true;
        for (int i = 0; i < movementStopFlags.Length; i++)
        {
            if (!movementStopFlags[i].activeSelf)
            {
                allActive = false;
                break;
            }
        }

        if (!allActive)
        {
            return;
        }

        textBox.text = "Normalized Position: " + scrollView.horizontalNormalizedPosition;
        // slide 1 - <0.0, slide 3 - 0.16, slide 6 - 0.41, slide 7 - 0.5, slide 10 - 0.74, slide 13 - 1
        if (scrollView.horizontalNormalizedPosition < 0.15) {
            PlaySound(0);
        } else if (scrollView.horizontalNormalizedPosition >= 0.15 && scrollView.horizontalNormalizedPosition < 0.359) {
            PlaySound(1);
        } else if (scrollView.horizontalNormalizedPosition >= 0.360 && scrollView.horizontalNormalizedPosition < 0.497) {
            PlaySound(2);
        } else if (scrollView.horizontalNormalizedPosition >= 0.498 && scrollView.horizontalNormalizedPosition < 0.759) {
            PlaySound(3);
        } else if (scrollView.horizontalNormalizedPosition >= 0.750 && scrollView.horizontalNormalizedPosition < 0.959) {
            PlaySound(4);
        } else if (scrollView.horizontalNormalizedPosition >= 0.960 && scrollView.horizontalNormalizedPosition <= 1.2) {
            PlaySound(5);
        }

        // if (scrollView.horizontalNormalizedPosition < 0.1) {
        //     PlaySound(0);
        // } else if (scrollView.horizontalNormalizedPosition >= 0.15 && scrollView.horizontalNormalizedPosition < 0.2) {
        //     PlaySound(1);
        // } else if (scrollView.horizontalNormalizedPosition >= 0.397 && scrollView.horizontalNormalizedPosition < 0.450) {
        //     PlaySound(2);
        // } else if (scrollView.horizontalNormalizedPosition >= 0.498 && scrollView.horizontalNormalizedPosition < 0.550) {
        //     PlaySound(3);
        // } else if (scrollView.horizontalNormalizedPosition >= 0.600 && scrollView.horizontalNormalizedPosition < 0.650) {
        //     PlaySound(4);
        // } else if (scrollView.horizontalNormalizedPosition >= 0.800 && scrollView.horizontalNormalizedPosition <= 1.2) {
        //     PlaySound(5);
        // }
        // if (!hasPlayed && scrollView.horizontalNormalizedPosition > startScrollPosition && scrollView.horizontalNormalizedPosition < endScrollPosition)
        // {
        //     PlaySound();
        // }
    }

    public void PlaySound(int index)
    {
        if (!hasPlayed[index])
        {
            for (int i = 0; i < audioClips.Length; i++)
            {
                if (audioClips[i].isPlaying)
                {
                    audioClips[i].Stop();
                }
            }

            audioClips[index].Play(0);
            hasPlayed[index] = true;
            // // set previous audio to false
            // if (index > 0)
            // {
            //     hasPlayed[index - 1] = false;
            // }
        }
    }
}