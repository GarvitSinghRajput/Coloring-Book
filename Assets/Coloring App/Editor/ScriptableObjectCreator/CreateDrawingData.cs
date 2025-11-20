using System;
using Coloring_App.Scripts.StateMachine.Enums;
using UnityEditor;
using UnityEngine;

#if UNITY_EDITOR

public class CreateDrawingData : EditorWindow
{
    private static string location = "ScriptableObject/";
    private static DrawingCategoryHolder holder;

   [SerializeField] private  CharacterType characterType;

    private SerializedObject so;
    private SerializedProperty serializedProperty;

    [MenuItem("Assets/DrawingData/CreateDrawingCharacter", false, 2)]
    static void Init()
    {
        CreateDrawingData window = CreateInstance<CreateDrawingData>();
        window.position = new Rect(Screen.width / 2, Screen.height / 2 - 100, 600, 350);
        window.ShowPopup();
    }

    private void OnEnable()
    {
        so = new SerializedObject(this);
        serializedProperty = so.FindProperty("characterType");
    }


    void OnGUI()
    {
        using (new GUILayout.VerticalScope(EditorStyles.helpBox))
        {
            using (new GUILayout.VerticalScope(EditorStyles.helpBox))
            {
                GUILayout.Label(" \n \t \t \t \t Drawing Data Asset Creator \n", EditorStyles.boldLabel);
                if (GUI.Button (new Rect (position.width -70, 10, 50, 30), "close")) 
                    Close();
            }
            
            GUILayout.Label("(Note please select the objects that needs to be added to the scriptable object data)",
                EditorStyles.boldLabel);
            GUILayout.Space(30);
            GUILayout.Label("Select the Holder Scriptable Object", EditorStyles.boldLabel);
            GUILayout.Space(20);
            holder = (DrawingCategoryHolder) EditorGUILayout.ObjectField("Holder",holder,typeof(DrawingCategoryHolder), false);
            GUILayout.Space(20);
            if (so != null)
            {
                so.Update();
                EditorGUILayout.PropertyField(serializedProperty);
                so.ApplyModifiedProperties();
            }
 
            GUILayout.Space(20);
            GUILayout.Label($"Path To Create Inside Asset/{Application.productName}", EditorStyles.boldLabel);
            GUILayout.Space(20);
            location = EditorGUILayout.TextField(location, EditorStyles.textArea);
            GUILayout.Space(20);
            using (new EditorGUI.DisabledScope(Selection.objects.Length == 0))
            {
                if (GUILayout.Button("Create ScriptableObjects"))
                {
                    CreateDrawingDataScriptableObject();
                }
            }
            
  
            GUILayout.Space(15);
        }
    }

    // [MenuItem("Assets/DrawingData/CreateDrawingCharacter", false, 2)]
    public  void CreateDrawingDataScriptableObject()
    {

        
        Debug.LogFormat("Holder Count {0}", holder.DrawingCharacterHolder.Count);

       foreach (var selectedObject in Selection.objects)
        {
            string path = AssetDatabase.GetAssetPath(selectedObject);
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite == null)
            {
                //LogSystem.LogEvent("Not a sprite Object"); 
                return;
            }

            DrawingCharacterData scriptableObj =
                WebmobrilScriptableObject.CreateScriptableObject<DrawingCharacterData>();
            scriptableObj.Name = sprite.name;
            scriptableObj.sprite = sprite;
            WebmobrilScriptableObject.CreateAsset($"{Application.productName}/{location}/", sprite.name, scriptableObj);
            holder.AddDrawingCharacter( characterType, scriptableObj);
            EditorUtility.SetDirty(holder);
            Selection.activeObject = holder;
            EditorGUIUtility.PingObject(holder);
        }
    }
}

#endif