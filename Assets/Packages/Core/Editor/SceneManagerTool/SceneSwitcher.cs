#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.Overlays;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;

[Overlay(typeof(SceneView), id: ID_SCENE_VIEWER_OVERLAY, displayName: "SceneSwitcher")]
[Icon("Packages/com.webmobril.core/Sprites/Icons/unity_scene.png")] 
public class SceneSwitcher : Overlay
{
    private const string ID_SCENE_VIEWER_OVERLAY = "SceneSwitcher";
    private VisualElement root;
    private static string[] sceneList;
    private static readonly string extension = ".unity";
    private static FileInfo[] fileInfos;
    
    public override VisualElement CreatePanelContent()
    {
        root = new VisualElement
        {
            style =
            {
                width = new StyleLength(new Length(200, LengthUnit.Pixel)),
                backgroundColor = new StyleColor(Color.black),
                opacity = new StyleFloat(0.85f),
                fontSize = 14
            }
        };

        CreateSceneButtons();

        return root;
    }

    private void CreateSceneButtons()
    {
        root.Clear();
        UpdateSceneList();

        for (int i = 0; i < sceneList.Length; i++)
        {
            int tempIndex = i;
            var sceneButton = new Button(() => ButtonCallback(tempIndex));
            sceneButton.text = sceneList[i];
            root.Add(sceneButton);
        }
    }
    
    private void ButtonCallback(int selectedScene)
    {
        if (EditorSceneManager.GetActiveScene().isDirty)
        {
            int dialogResult = EditorUtility.DisplayDialogComplex(
                "Scene has been modified",
                "Do you want to save the changes you made in the current scene?",
                "Save", "Don't Save", "Cancel");

            switch (dialogResult)
            {
                case 0: //Save and open the new scene
                    EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
                    EditorSceneManager.OpenScene(fileInfos[selectedScene].GetFileAssetLocation());
                    break;
                case 1: //Open the new scene without saving current.
                    EditorSceneManager.OpenScene(fileInfos[selectedScene].GetFileAssetLocation());
                    break;
                case 2: //Cancel process (Basically do nothing for now.)
                    break;
                default:
                    Debug.LogWarning("Something went wrong when switching scenes.");
                    break;
            }
        }
        else
        {
            EditorSceneManager.OpenScene(fileInfos[selectedScene].GetFileAssetLocation());
        }
    }

    private static void UpdateSceneList()
    {
        var productNamePath = Application.dataPath + "/" + Application.productName;
        var filePath = (Directory.Exists(productNamePath)) ? productNamePath : Application.dataPath;
        fileInfos = GetSceneFilesInfo(filePath);
        sceneList = fileInfos.GetFileArrayNames();
    }
    
    private static FileInfo[] GetSceneFilesInfo(string dirPath)
    {
        try
        {
            DirectoryInfo dir = new DirectoryInfo(dirPath);
            FileInfo[] info = dir.GetFiles($"*{extension}", SearchOption.AllDirectories);
            return info;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}
#endif