using System;
using System.IO;
using Drawing.SaveDrawing;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/Character", order = 1)]
public class DrawingCharacterData : ScriptableObject
{
    public Sprite sprite;
    public string Name = string.Empty;
    public string EditedSprite;
    public string JsonData;
    public Sprite StickerBook;
    public string StickerName;
    public Texture2D Texture2D;
    public Sprite characterCardEng;
    public Sprite characterCardKor;
    public Color nameColor;
    
    private string path => $"{Application.persistentDataPath}/{Name}.txt";
    public bool HasSavedData => (Name != string.Empty) && File.Exists(path);

    public string PathLocation => path;

    public bool IsTempData => (Name == string.Empty);
    
    public Sprite GetUpdatedSprite()
    {
        if (!HasSavedData)
        {
            return this.sprite;
        }
        //
        //
        // if (string.IsNullOrEmpty(EditedSprite))
        // {
        string JsonData = File.ReadAllText(path);
        if (string.IsNullOrEmpty(JsonData) || string.IsNullOrWhiteSpace(JsonData))
        {
            
            return this.sprite;
        }
        DrawingSaveData drawingData = JsonConvert.DeserializeObject<DrawingSaveData>(JsonData);
        EditedSprite = drawingData.UpdatedScreenShot;
        this.JsonData = drawingData.DrawingJson;
        // }
        Texture2D tex = new Texture2D(2, 2);
        byte[] bytes = Convert.FromBase64String(EditedSprite);
        tex.LoadImage(bytes);
        Texture2D = tex;
        Sprite sprite = Sprite.Create(tex, new Rect(0.0f, 0.0f, tex.width, tex.height), new Vector2(0.5f, 0.5f),
            100.0f);
        return sprite;
    }
    
    public Sprite GetStickerSprite()
    {
        if (!HasSavedData)
        {
            return this.StickerBook;
        }

        // if (string.IsNullOrEmpty(EditedSprite))
        // {
        // }
        string JsonData = File.ReadAllText(path);
        if (string.IsNullOrEmpty(JsonData) || string.IsNullOrWhiteSpace(JsonData))
        {
            return this.StickerBook;
        }
        DrawingSaveData drawingData = JsonConvert.DeserializeObject<DrawingSaveData>(JsonData);
        EditedSprite = drawingData.UpdatedScreenShot;
        this.JsonData = drawingData.DrawingJson;
        Texture2D tex = new Texture2D(2, 2);
        byte[] bytes = Convert.FromBase64String(EditedSprite);
        tex.LoadImage(bytes);
        Texture2D = tex;
        Sprite sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f),
            500.0f);
        return sprite;
    }
    
}