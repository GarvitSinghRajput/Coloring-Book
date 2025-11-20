using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UnlockTrain : MonoBehaviour
{
    [SerializeField] private GameObject[] locks; 
    [SerializeField] private GameObject[] grayTrain; 

    public void Unlock()
    {
        foreach (var lockObj in locks)
        {
           // lockObj.SetActive(false);
        }

        foreach (var grayTrain in grayTrain)
        {
           // grayTrain.SetActive(false);
        }
    }

    public void Lock()
    {
        foreach (var lockObj in locks)
        {
          // lockObj.SetActive(true);
        }
        
        foreach (var grayTrain in grayTrain)
        {
          //  grayTrain.SetActive(true);
        }
    }
}
