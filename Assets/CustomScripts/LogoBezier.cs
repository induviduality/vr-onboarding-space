using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LogoBezier : MonoBehaviour
{
    public Transform[] routes;
    public int routeToGo;

    private float tParam; // param of the T in the curve
    private float currentSpeed; // Current speed of the movement

    private Vector3 objectPosition;

    public float speedModifier;

    private bool coroutineAllowed;

    public bool loopPath;
    public GameObject movementStopFlag;

    public GameObject logoPoked;

    public TMPro.TextMeshProUGUI textBox;

    // Start is called before the first frame update
    void Start()
    {
        tParam = 0f;
        currentSpeed = 0f; // Initialize current speed to 0
        coroutineAllowed = true;
        movementStopFlag.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (coroutineAllowed)
        {
            if (logoPoked.activeSelf)
            {
                StartCoroutine(GoByTheRoute(routeToGo));
            }
        }
    }

    private IEnumerator GoByTheRoute(int routeNumber)
    {
        coroutineAllowed = false;

        Vector3 p0 = routes[routeNumber].GetChild(0).position;
        Vector3 p1 = routes[routeNumber].GetChild(1).position;
        Vector3 p2 = routes[routeNumber].GetChild(2).position;
        Vector3 p3 = routes[routeNumber].GetChild(3).position;

        while (tParam < 1)
        {
            // Increment current speed until it reaches speedModifier
            currentSpeed = Mathf.Min(currentSpeed + Time.deltaTime, speedModifier);

            tParam += Time.deltaTime * currentSpeed; // Use currentSpeed instead of speedModifier

            objectPosition = Mathf.Pow(1 - tParam, 3) * p0 +
                             3 * Mathf.Pow(1 - tParam, 2) * tParam * p1 +
                             3 * (1 - tParam) * Mathf.Pow(tParam, 2) * p2 +
                             Mathf.Pow(tParam, 3) * p3;

            transform.position = objectPosition;
            yield return new WaitForEndOfFrame();
        }

        movementStopFlag.SetActive(true);
        tParam = 0f;
        currentSpeed = 0f; // Reset current speed after movement

        routeToGo += 1;

        if (loopPath && routeToGo > routes.Length - 1)
        {
            routeToGo = 0;
        }

        coroutineAllowed = true;
    }
}
