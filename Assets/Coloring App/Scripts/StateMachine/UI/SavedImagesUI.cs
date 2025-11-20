using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Coloring_App.Scripts.StateMachine.Enums;
using Drawing.SaveDrawing;
using Event;
using Newtonsoft.Json;
using StateMachine;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
using Button = UnityEngine.UI.Button;

public class SavedImagesUI : UIBase
{
    [SerializeField] private UIEnums stateEnum;

    [SerializeField] private Button backButton;
    [SerializeField] private ScrollRect scrollRect;
    [SerializeField] private Transform content;
    [SerializeField] private Sticker sticker;

    [SerializeField] private DrawingCategoryHolder holder;


    [SerializeField] private Button StickerBookBtn;
    [SerializeField] private Sprite greySprite, yellowSprite;

    [SerializeField] private StickerPopupUI stickerPopup;

    [SerializeField] private List<Sticker> stickerBoxes;
    private StickerResponse result = new StickerResponse();

    private string catagory = "ColouringGame";
    private int totalServerSet;

    [SerializeField] private Outline submitButtonOutline;
    [SerializeField] private Color greyOutlineColor, yelloOutlineColor;

  //  [SerializeField] private Image enableButtonUI;
    
    public override void AddListener()
    {
        base.AddListener();
        backButton.onClick.AddListener(OnClickOnbackButton);
        StickerBookBtn.onClick.AddListener(OnClick_StickerPopup);
    }

    private void Start()
    {
        scrollRect.verticalNormalizedPosition = 1f;
        StickerBookBtn.enabled = false;
        submitButtonOutline.effectColor = greyOutlineColor;
        
        ShowStickerBookContent();
    }

    public override void Setup()
    {
        scrollRect.verticalNormalizedPosition = 1f;
        StickerBookBtn.enabled = false;
        submitButtonOutline.effectColor = greyOutlineColor;
        totalServerSet = 0;
        base.Setup();
        //ClearPrefabs();
        if (stickerBoxes.Count == 0)
        {
            ShowStickerBookContent();
        }

        var count = PlayerPerfHandler.GetInt(PlayerPerfKey.StickerDrawingCount);
        if (count.hasKey)
        {
           // totalServerSet = count.data;
        }
        CallGetStickerAPi();
    }

    private void CallGetStickerAPi()
    {
        PopUpController.ShowLoading(true);
        // if (GameData.characterStickerData != null)
        // {
        //     Debug.Log("Inside Null CHaracter data ");
        //     if (GameData.currentStickerDrawingID == String.Empty && GameData.currentCharacterDrawingID == String.Empty)
        //     {
        //         Debug.Log("Inside Null current character data ");
        //         PopUpController.ShowLoading(false);
        //         return;
        //     }
        //     Debug.Log("Passed Null current character data :"+GameData.currentStickerDrawingID);
        //     if (GameData.lastSavedData == string.Empty)
        //     {
        //         PopUpController.ShowLoading(false);
        //         return;
        //     }
        //     string id = String.Empty;
        //
        //     if (GameData.currentCharacterDrawingID != String.Empty)
        //     {
        //         id = GameData.currentCharacterDrawingID;
        //     }
        //     else if (GameData.currentStickerDrawingID != String.Empty)
        //     {
        //         id = GameData.currentStickerDrawingID;
        //     }
        //     if (id == string.Empty)
        //     {
        //         PopUpController.ShowLoading(false);
        //         return;
        //     }
        //
        //
        //     foreach (var stickerBox in stickerBoxes)
        //     {
        //         if (stickerBox._Name == id)
        //         {
        //             Debug.Log("Drawing Box matched : " + stickerBox._Name);
        //             var data = JsonConvert.DeserializeObject<DrawingSaveData>(GameData.lastSavedData);
        //             stickerBox.setDataFromServer = true;
        //             stickerBox.SetStickerData(data);
        //             //totalServerSet++;
        //             //PlayerPerfHandler.Save(PlayerPerfKey.StickerDrawingCount,totalServerSet);
        //             StickerBookBtn.interactable = totalServerSet >= 60;
        //             GameData.currentStickerDrawingID = string.Empty;
        //             break;
        //         }
        //
        //         if (stickerBox.setDataFromServer)
        //         {
        //             totalServerSet++;
        //             
        //         }
        //     }
        //     PopUpController.ShowLoading(false);
        //     return;
        //     
        // }
        StickerGetData stickerGetData = new StickerGetData(catagory);
        GetStickerAPI.GetStickerData(stickerGetData,StickerDataCallBack);
    }

    private void StickerDataCallBack(bool succeded,StickerResponse _result)
    {
        if (!succeded)
        {
            CallGetStickerAPi();
            return;
        }
        if (!_result.succeeded)
        {
            Debug.Log("data" + _result.ResponseMessage);
            return;
        }
        this.result = _result;
        if (result.result == null)
        {
            Debug.Log("It has not data");
            PopUpController.ShowLoading(false);
            return;
        }
       
        DrawingCharacterData[] drawingCharacterDatas = holder.GetDrawingCharacterData(CharacterType.ColouringGame);
        
        for (int i = 0; i < stickerBoxes.Count; i++)
        {
            Sticker drawingListPrefab = stickerBoxes[i];
            
            foreach (var t in _result.result.list)
            {
                if (/*GameData.characterStickerData == null &&*/ drawingListPrefab._Name == t.name)
                {
                    drawingListPrefab.setDataFromServer = true;
                    drawingListPrefab.SetStickerData(t,drawingCharacterDatas[i].Name,drawingCharacterDatas[i],t._id);
                    //Debug.Log($"Name matched of {drawingCharacterDatas[i].Name} with {t.name}");
                }
               
            }
          
        }
   
        StickerBookBtn.transform.SetAsLastSibling();
        if (_result.result.count >= 60)
        { 
            StickerBookBtn.image.sprite = yellowSprite;
            StickerBookBtn.enabled = true;
            submitButtonOutline.effectColor = yelloOutlineColor;
        }
        else
        {
            StickerBookBtn.image.sprite = greySprite;
            StickerBookBtn.enabled = false;
            submitButtonOutline.effectColor = greyOutlineColor;
        }

        totalServerSet = _result.result.count;
        PlayerPerfHandler.Save(PlayerPerfKey.StickerDrawingCount,totalServerSet);
        GameData.characterStickerData = this.result.result;
        PopUpController.ShowLoading(false);
        
    }


    public void ClearPrefabs()
    {
        
        foreach (Transform sticker in content)
        {
            if (StickerBookBtn.transform == sticker)
            {
                continue;
            }
            Destroy(sticker.gameObject);
        }
        stickerBoxes.Clear();
    }
    
    private void ShowStickerBookContent()
    {
        PopUpController.ShowLoading(true);
        ClearPrefabs();
        
        DrawingCharacterData[] drawingCharacterDatas = holder.GetDrawingCharacterData(CharacterType.ColouringGame);
        foreach (var characterData in drawingCharacterDatas)
        {
            Sticker sticker = Instantiate(this.sticker, content);
            sticker.SetStickerData(characterData);
            stickerBoxes.Add(sticker);
        }
        
        StickerBookBtn.transform.SetAsLastSibling();
       // PopUpController.ShowLoading(false);
    }


    private void OnClickOnbackButton()
    {
        CustomEvent.EmitEvent(EventEnum.ChangeState, UIEnums.MyScreenPage);
        SoundFxManager.PlaySfx?.Invoke(ClipEnum.ButtonClick);
    }

    public override void RemoveListener()
    {
        base.RemoveListener();
        backButton.onClick.RemoveListener(OnClickOnbackButton);
        StickerBookBtn.onClick.RemoveListener(OnClick_StickerPopup);
        //ClearPrefabs();
        
    }

    private void OnClick_StickerPopup()
    {
        stickerPopup.gameObject.SetActive(true);
    }

    public override void InitializeUIState()
    {
        base.InitializeUIState();
        CastEnum(stateEnum);
    }
}