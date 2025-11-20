using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Drawing.SaveDrawing
{
    [CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/Material", order = 1)]
    public class MaterialDrawingHolder : ScriptableObject
    {
   [NonReorderable]     public List<MaterialData> DrawingMaterialHolder;
     [NonReorderable]   public List<SpriteData> SpriteData;

        public Material GetMaterial(string key)
        {
            foreach (var materialData in DrawingMaterialHolder)
            {
                if (key.Contains(materialData.Key))
                {
                    return materialData.Material;
                }
            }

            Debug.LogWarningFormat("Key was not found for the material {0}", key);
            return null;
        }
        
        public void GetMaterial(Material material)
        {
            foreach (var materialData in DrawingMaterialHolder)
            {
                if (material == materialData.Material)
                {
                    Debug.LogFormat("FoundMaterialInHolder");
                    return ;
                }
            }

            Debug.LogWarningFormat("Key was not found for the material {0}", material.name);
            return ;
        }


        public Sprite GetSprite(string key)
        {
            foreach (var spriteData in SpriteData)
            {
                if (spriteData.Key.Equals(key))
                {
                    return spriteData.sprite;
                }
            }

            Debug.LogWarningFormat("Key was not found for the material {0}", key);
            return null;
        }
        
        
    }
}