#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

public class WebmobrilScriptableObject
{
    private static string root = "Assets/";
    private static string extension = ".asset";

    public static T CreateScriptableObject<T>()
    {
        ScriptableObject obj = ScriptableObject.CreateInstance(typeof(T));
        T changeType = (T) Convert.ChangeType(obj, typeof(T));
        return changeType;
        // obj.SetData("test1","This is for Test Only");
    }

    public static void CreateAsset(string path, string name, Object obj)
    {
        string location = root + path + name + extension;
        Debug.LogFormat("location {0}", location);
        if (!Directory.Exists(root+path))
        {
            LogSystem.LogEvent("Directory doesnt exits");
            Directory.CreateDirectory(root+path);
            AssetDatabase.Refresh();
        }
        AssetDatabase.CreateAsset(obj, location);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Selection.activeObject = obj;
        EditorGUIUtility.PingObject(obj);

        //EditorUtility.DisplayDialog("Error", "Asset Created Sucessfully", "ok");
    }
}
#endif