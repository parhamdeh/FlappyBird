using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PipeCollector : MonoBehaviour
{
    private GameObject[] pipeHolders;
    private float distance = 3.1f;
    private float lastPipeX;
    private float PipeMin = -1.5f;
    private float PipeMax = 2.4f;
    void Awake()
    {
        pipeHolders = GameObject.FindGameObjectsWithTag("PipeHolder");

        for (int i = 0; i < pipeHolders.Length; i++)
        {
            Vector3 temp = pipeHolders[i].transform.position;
            temp.y = Random.Range(PipeMin, PipeMax);
            pipeHolders[i].transform.position = temp;
        }
        lastPipeX = pipeHolders[0].transform.position.x;

        for (int i = 0; i < pipeHolders.Length; i++)
        {
            if (lastPipeX < pipeHolders[i].transform.position.x)
            {
                lastPipeX = pipeHolders[i].transform.position.x;
            }
        }

    }
    void OnTriggerEnter2D(Collider2D target)
    {
        if (target.tag == "PipeHolder")
        {
            Vector3 temp = target.transform.position;

            temp.x = lastPipeX + distance;
            temp.y = Random.Range(PipeMin, PipeMax);

            target.transform.position = temp;
            lastPipeX = temp.x;
        }
        
    }
    
  
}
