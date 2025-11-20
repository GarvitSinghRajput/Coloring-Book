using System;
using Event;
using UnityEngine;
using UnityEngine.UI;

namespace Drawing.SaveDrawing
{
    public class Sticker : MonoBehaviour
    {
     [SerializeField]   private Image DefaultStickerImage;
     [SerializeField]   private Image StickerImage;
     [SerializeField]   private Text StickerText;
     [SerializeField] private Button stickerButton;
     private string drawingData;
     private string base64Data;
     private Texture2D texture2D;

     public bool setDataFromServer;

     public string _Name => drawingCharacterData.Name;
     public string ID { get; private set; }
     private DrawingCharacterData drawingCharacterData;
     
     
     
     
     

        public void SetStickerData(DrawingCharacterData characterData )
        {

            this.drawingCharacterData = characterData;
            if (characterData.HasSavedData)
            {
                StickerImage.sprite = characterData.GetStickerSprite();
                drawingData = characterData.JsonData;

            }
            else
            {
                DefaultStickerImage.sprite =  characterData.GetStickerSprite();
            }

            if (GameData.language == Language.English)
            {
                StickerText.text = characterData.Name;
            }
            else
            {
                StickerText.text = characterData.StickerName;
            }

            StickerText.color = characterData.nameColor;
            
            
            EnableSticker(characterData.HasSavedData);
        }

        public void SetStickerData(Stickers.List _data,string _stickerName, DrawingCharacterData data,string drawingID)
        {
            this.drawingCharacterData = data;
            drawingData = _data.drawingObj;
            base64Data = _data.base64Image;
            ID = drawingID;
            StickerText.text = GameData.language == Language.English ? data.Name : data.StickerName;
            StickerImage.sprite = _data.GetSprite();
            texture2D = _data.Texture2D;
            EnableSticker(true);
        }

        public void SetStickerData(DrawingSaveData drawingSaveData)
        {
            drawingData = drawingSaveData.DrawingJson;
            StickerImage.sprite = GetStickerSprite(drawingSaveData.UpdatedScreenShot);
        }
        

        private void EnableSticker(bool hasSticker)
        {
            StickerImage.enabled = hasSticker;
            DefaultStickerImage.enabled = !hasSticker;
        }

        private void OnEnable()
        {
            stickerButton.onClick.AddListener(OnClickStickerButton);
        }

        private void OnDisable()
        {
            stickerButton.onClick.RemoveListener(OnClickStickerButton);
        }

       

        public void OnClickStickerButton()
        {
           
            DrawingCustomizationUI.GetStickerData(new StickerData(StickerImage.sprite,StickerText.text,drawingData) , drawingCharacterData,texture2D,base64Data);
            CustomEvent.EmitEvent(EventEnum.ChangeState,UIEnums.DrawingCustomization);
        }
        
        public Sprite GetStickerSprite(string base64Data)
        {
        
            Texture2D tex = new Texture2D(2, 2);
            byte[] bytes = Convert.FromBase64String(base64Data);
            tex.LoadImage(bytes);
            tex.Compress(true);
            texture2D = tex;
            Sprite sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f),
                500.0f);
            return sprite;
        }
    }
}