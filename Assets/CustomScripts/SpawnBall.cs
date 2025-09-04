using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class SpawnBall : MonoBehaviour
{
    public GameObject prefab;

    public OVRInput.Controller leftHandController;
    public OVRInput.Controller rightHandController;
    [SerializeField] TextMeshPro m_Object;

    public float spawnSpeed = 5f; 
    private float speedIncrement = 0.25f; 

    // Start is called before the first frame update
    void Start()
    {
        m_Object.text = "Speed: " + spawnSpeed.ToString();

    }

    // Update is called once per frame
    void Update()
    {
        if (OVRInput.GetDown(OVRInput.Button.PrimaryIndexTrigger, leftHandController))
        {
            GameObject spawnedBall = Instantiate(prefab, transform.position, Quaternion.identity);
            Rigidbody spawnedBallRB = spawnedBall.GetComponent<Rigidbody>();
            spawnedBallRB.velocity = transform.forward * spawnSpeed;
        }

        if (OVRInput.Get(OVRInput.Axis2D.PrimaryThumbstick).y > 0 || OVRInput.Get(OVRInput.Axis2D.SecondaryThumbstick).y > 0) {
            spawnSpeed += speedIncrement;
        }

        if (OVRInput.Get(OVRInput.Axis2D.PrimaryThumbstick).y < 0 || OVRInput.Get(OVRInput.Axis2D.SecondaryThumbstick).y < 0) {
            if (spawnSpeed > 0) {    
                spawnSpeed -= speedIncrement;
            }
        }
    }
}
