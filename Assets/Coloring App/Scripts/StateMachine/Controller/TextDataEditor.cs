using UnityEditor;
using UnityEngine;


#if UNITY_EDITOR



//[CustomEditor(typeof(TextDataHolder))]
public class TextDataEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        if (GUILayout.Button("Serialize"))
        {
            TextDataHolder textDataHolder = (TextDataHolder) target;
           // textDataHolder.MakeJson();
        }
    }
}

#endif