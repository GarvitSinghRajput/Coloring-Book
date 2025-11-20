using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SceneChanger : MonoBehaviour
{
    private void Start()
    {
        Debug.unityLogger.logEnabled = Application.isEditor;
        OnVideoEnd();
    }

    public void OnVideoEnd()
    {
        StartCoroutine(WhenVideoEnd());
    }

    IEnumerator WhenVideoEnd()
    {
        yield return new WaitForSeconds(4f);
        Debug.Log("Changing Scene");
        Application.LoadLevel("MainMenu");
    }
}
