using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using OVR;

public class LogTest : MonoBehaviour
{
    public GameObject cube;

    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("Start");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void toggle()
    {
        cube.SetActive(!cube.activeSelf);
    }
}
