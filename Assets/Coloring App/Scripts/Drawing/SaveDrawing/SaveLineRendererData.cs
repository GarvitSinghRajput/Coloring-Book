using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

namespace Drawing.SaveDrawing
{
    public class SaveLineRendererData : MonoBehaviour
    {
        [NonReorderable] public List<LineRendererData> lineRendererDatas = new List<LineRendererData>();
        [SerializeField] private GameObject LinePrefab;
        // [SerializeField] private Transform InstantiatePos;
        [SerializeField] private MaterialDrawingHolder materialDrawingHolder;
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.LeftAlt))
            {
                //GetLineRendererData(InstantiatePos.GetChild(0));
            }

            if (Input.GetKeyDown(KeyCode.LeftShift))
            {
                //DrawLineRendererData(lineRendererDatas);
            }
        }

        public string GetLineRendererData(Transform transform)
        {
           // List<LineRendererData> lineRendererDatas = new List<LineRendererData>();
            foreach (Transform childs in transform)
            {
                if (!childs.gameObject.activeInHierarchy)
                {
                    continue;
                }
                
                LineRenderer lineRenderer = childs.GetComponent<LineRenderer>();
                if (lineRenderer == null)
                {
                    continue;
                }

                LineRendererData data = new LineRendererData();
                data.transformScale = childs.transform.localScale;
                data.MaterialKey = lineRenderer.material.name;
                data.color = lineRenderer.colorGradient;
                data.Positions = new Vector3[lineRenderer.positionCount];
                lineRenderer.GetPositions(data.Positions);
                data.width = lineRenderer.widthCurve;
                var material = lineRenderer.material;
                data.MaterialKey = material.name;
                data.EndCapVertices = lineRenderer.endWidth;
                data.TextureMode = lineRenderer.textureMode;
                // Debug.lo
                data.layerOrder = lineRenderer.sortingOrder;
                if (material.mainTexture != null)
                {
                    data.SpriteKey = material.mainTexture.name;
                }
            
                lineRendererDatas.Add(data);
               // Debug.LogFormat("SpriteName {0}", lineRenderer.material.mainTexture.name);
                
            }

            DrawingLineRendererData drawingLineRendererData = new DrawingLineRendererData();
            foreach (var data in lineRendererDatas)
            {
                string jsonData = JsonUtility.ToJson(data);
                drawingLineRendererData.DrawingData.Add(jsonData);
            }

            //  Debug.LogFormat("Data Added {0}", lineRendererDatas.Count);
            string JsonData = JsonConvert.SerializeObject(drawingLineRendererData);


            return JsonData;
        }

        public void DeserializeAndShowData(string json , Transform parentPos)
        {
            Debug.LogFormat("DeserializeJson {0}", json);
            
            DrawingLineRendererData drawingLineRendererData =
                JsonConvert.DeserializeObject<DrawingLineRendererData>(json);
          
            foreach (var data in drawingLineRendererData.DrawingData)
            {
                LineRendererData lineRendererData = JsonUtility.FromJson<LineRendererData>(data);
                Debug.Log("JSON = \n" + data);
                RenderLineFromData(lineRendererData , parentPos);
            }
        }

        public void DrawLineRendererData(List<LineRendererData> lineRendererDatas , Transform parentPos)
        {
            foreach (var rendererData in this.lineRendererDatas)
            {
                RenderLineFromData(rendererData , parentPos);
            }
        }

        private void RenderLineFromData(LineRendererData rendererData , Transform parentPos)
        {
            GameObject gameObject = Instantiate(LinePrefab, parentPos);
            LineRenderer lineRenderer = gameObject.GetComponent<LineRenderer>();
            Material material = materialDrawingHolder.GetMaterial(rendererData.MaterialKey);
            Sprite sprite = materialDrawingHolder.GetSprite(rendererData.SpriteKey);

            Debug.LogFormat("RenderingLineeee");

            if (material != null)
            {
                lineRenderer.material = material;
            }

            if (sprite != null)
            {
                var croppedTexture = new Texture2D( (int)sprite.rect.width, (int)sprite.rect.height );
                var pixels = sprite.texture.GetPixels(  (int)sprite.textureRect.x, 
                    (int)sprite.textureRect.y, 
                    (int)sprite.textureRect.width, 
                    (int)sprite.textureRect.height );
                croppedTexture.SetPixels( pixels );
                croppedTexture.Apply();
                lineRenderer.material.mainTexture = croppedTexture;
                lineRenderer.material.mainTexture.name = rendererData.SpriteKey;
            }
            gameObject.transform.localScale = rendererData.transformScale;
            //Debug.LogFormat("PositionsCount {0}", rendererData.Positions.Length);
            lineRenderer.positionCount = rendererData.Positions.Length;
            lineRenderer.SetPositions(rendererData.Positions);
            lineRenderer.colorGradient = rendererData.color;
            lineRenderer.widthCurve = rendererData.width;
            lineRenderer.endWidth = rendererData.EndCapVertices;
            lineRenderer.textureMode = rendererData.TextureMode;
            lineRenderer.sortingOrder = rendererData.layerOrder;



        }
    }
}