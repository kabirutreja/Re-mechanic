using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Delay : MonoBehaviour
{
    public GameObject layers;
    void Start()
    {
        // Call this wherever you want the timer to start
        StartCoroutine(WaitforUps());
    }

    IEnumerator WaitforUps()
    {
        // Wait for 2 seconds
        yield return new WaitForSeconds(1.5f);
        layers.SetActive(true);
    }

}
