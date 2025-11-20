/*
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

[CustomEditor(typeof(ChangeComponent))]
public class ChangeComponentEditor : Editor
{


    

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        GUILayout.Space(10);
        if (GUILayout.Button("Change Component"))
        {
            var gameObjects = FindObjectsOfType<TextMeshProUGUI>(true);
            List<GameObject> objs = new List<GameObject>();
            foreach (var obj in gameObjects)
            {
            
            
                Object[] g = new Object[1];
                g[0] = obj;
                var dependencies = EditorUtility.CollectDeepHierarchy(g);
                List<UnityEngine.Object> matches = new List<UnityEngine.Object>();
                for (var index = 0; index < dependencies.Length; index++)
                {
                    matches.Add(dependencies[index]);
                }

                for (int i = 0; i < matches.Count; i++)
                {
                    matches[i] = null;
                }

                objs.Add(obj.gameObject);
                DestroyImmediate(obj.GetComponent<TextMeshProUGUI>());
           
            }


            foreach (var obj in objs)
            {
           
                obj.AddComponent<Text>();
            }
        }
    }
    

}
*/


