using System;
using Coloring_App.Scripts.StateMachine.Enums;
using Drawing.SaveDrawing;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class DrawingListPrefab : MonoBehaviour
{
    private DrawingCharacterData characterData;
    [SerializeField] private Image imageSprite;
    [SerializeField] private Button button;
    [SerializeField] private Image bg;
    [SerializeField] private Sprite[] newRandomBoxImages;

    public bool setDataFromServer;
    private string drawingData;

    public string drawingDataId { get; private set; }

    public string boxName => characterData.Name;
    // [SerializeField] private int x;

   
 

    private void Start()
    {
        // x = Random.Range(0, 3);
        // bg.sprite = newRandomBoxImages[x];
        //transform.Rotate(new Vector3(0,0,Random.Range(-1.5f,1.5f)));
    }

    private void OnEnable()
    {
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(SelectDrawingImage);
    }

  

   

    private void SelectDrawingImage()
    {
        DrawingData.drawingCharacterData = characterData;
        DrawingData.drawingJsonData = drawingData;
        //GameData.currentCharacterDrawingID = drawingDataId;
        //GameData.currentStickerDrawingID = drawingDataId;
        if (setDataFromServer)
        {
            DrawingData.currentType = CharacterType.ColouringGame;
        }
        GameData.currentCharacterDrawingID = boxName;
        GameData.currentStickerDrawingID = boxName;
        DrawingData.DrawingType = DrawingType.Normal;
        SceneManager.LoadScene(2 , LoadSceneMode.Additive);
    }

    public void SetData(DrawingCharacterData drawingCharacterData)
    {
        characterData = drawingCharacterData;
        SetUI();
    }
    
    public void SetData(DrawingCharacterData drawingCharacterData , int index , int firstLineMax)
    {
        int borderIndex = index % 3;
        
        if (index >= firstLineMax)
        {
            borderIndex += 1;
            borderIndex = borderIndex >= 3 ? 0 : borderIndex;
        }
        
        bg.sprite = newRandomBoxImages[borderIndex];
        characterData = drawingCharacterData;
        SetUI();
    }
    
    public void SetStickerData(Stickers.List _data,string _stickerName, DrawingCharacterData data, int index, int firstLineMax, string drawingId)
    {
        int borderIndex = index % 3;
        if (index >= firstLineMax)
        {
            borderIndex += 1;
            borderIndex = borderIndex >= 3 ? 0 : borderIndex;
        }
        
        this.characterData = data;
        drawingData = _data.drawingObj;
        drawingDataId = drawingId;
       
        imageSprite.sprite = _data.GetSprite();
        
        bg.sprite = newRandomBoxImages[borderIndex];
      
    }

    public void SetData(DrawingSaveData drawingSaveData)
    {
        drawingData = drawingSaveData.DrawingJson;
        imageSprite.sprite = GetStickerSprite(drawingSaveData.UpdatedScreenShot);
        
    }
   

    private void SetUI()
    {
        imageSprite.sprite = characterData.GetUpdatedSprite();
    }
    
    public Sprite GetStickerSprite(string base64Data)
    {
        
        Texture2D tex = new Texture2D(2, 2);
        byte[] bytes = Convert.FromBase64String(base64Data);
        tex.LoadImage(bytes);
        tex.Compress(true);
        Sprite sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f),
            500.0f);
        return sprite;
    }
}