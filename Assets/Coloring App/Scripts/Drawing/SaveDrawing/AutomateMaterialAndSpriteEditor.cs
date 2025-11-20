using UnityEditor;
using UnityEngine;

namespace Drawing.SaveDrawing
{
    #if UNITY_EDITOR
    [CustomEditor(typeof(AutomateMaterialAndSprite))]
    public class AutomateMaterialAndSpriteEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();
            AutomateMaterialAndSprite automateMaterialAndSprite = (AutomateMaterialAndSprite) target;
            if (GUILayout.Button("AutomateMaterialSelected"))
            {
            }

            if (GUILayout.Button("AutomateSpriteSelected"))
            {
                foreach (var selectedObject in Selection.objects)
                {
                    string path = AssetDatabase.GetAssetPath(selectedObject);
                    Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                    SpriteData spriteData = new SpriteData {sprite = sprite, Key = sprite.name};
                    automateMaterialAndSprite.materialDrawingHolder.SpriteData.Add(spriteData);
                    EditorUtility.SetDirty(automateMaterialAndSprite.materialDrawingHolder);
                    Selection.activeObject = automateMaterialAndSprite.materialDrawingHolder;
                    EditorGUIUtility.PingObject(automateMaterialAndSprite.materialDrawingHolder);
                }
            }
        }
    }
    #endif
}