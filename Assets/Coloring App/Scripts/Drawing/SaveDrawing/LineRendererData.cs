using System;
using UnityEngine;

namespace Drawing.SaveDrawing
{
    [Serializable]
    public class LineRendererData
    {
        public Vector3 transformScale;
        public string MaterialKey;
        public Gradient color;
        public Vector3[] Positions;
        public AnimationCurve width;
        public string SpriteKey;
        public float EndCapVertices;
        public LineTextureMode TextureMode;
        public int layerOrder;
    }
}