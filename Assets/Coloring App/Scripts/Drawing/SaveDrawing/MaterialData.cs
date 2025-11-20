using System;
using UnityEngine;

namespace Drawing.SaveDrawing
{
    [Serializable]
    public class MaterialData
    {
        public string Key;
        public Material Material;
    }

    
    [Serializable]
    public class SpriteData
    {
        public string Key;
        public Sprite sprite;
    }
    
    
}