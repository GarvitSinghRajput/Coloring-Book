using System;
using System.Collections;
using System.Collections.Generic;
using Coloring_App.Scripts.StateMachine.Enums;
using Drawing.SaveDrawing;
using StateMachine;
using UnityEngine;
using UnityEngine.UI;
using Unity.VisualScripting;
using UnityEngine.SceneManagement;
using CustomEvent = Event.CustomEvent;


public class ChooseDrawingUI : UIBase
{
    [SerializeField] private UIEnums stateEnum;
    [SerializeField] private Button backButton, completionButton;
    [SerializeField] private Sprite graySprite, yellowSprite;

    [SerializeField] private Transform content;
    
    [SerializeField] private ChooseStickerImage sticker;

 //   [SerializeField] private DrawingCategoryHolder holder;
    [SerializeField] private string catagory = "ColouringGame";
    public List<Stickers.List> StickerData = new ();
    public List<Stickers.List> SelectedStickerData = new ();

    public bool CanSelect => SelectedStickerData.Count < 5;

    [SerializeField] private List<ChooseStickerImage> stickersImages = new();

    private int selectedStickers => SelectedStickerData.Count;
    [SerializeField] private Button leftButton;
    [SerializeField] private Button rightButton;
    [SerializeField] private ScrollRect scrollRect;
    [SerializeField] private float speed;
    
    
    public override void InitializeUIState()
    {
        base.InitializeUIState();
        CastEnum(stateEnum);
    }

    public override void Setup()
    {
        base.Setup();
        completionButton.enabled = false;
        completionButton.image.sprite = graySprite;
        ShowStickerBookContent();
    }

    public override void ClearSetup()
    {
        base.ClearSetup();
        //selectedStickers = 0;
        foreach (var s in stickersImages)
        {
            Destroy(s.gameObject);
        }
        stickersImages.Clear();
        SelectedStickerData.Clear();
        StickerData.Clear();
    }


    private void ShowStickerBookContent()
    {
        PopUpController.ShowLoading(true);
        var category = catagory;
        StickerGetData stickerGetData = new StickerGetData(category);
        GetStickerAPI.GetStickerData(stickerGetData,StickerDataCallBack);
    }

   

    private void StickerDataCallBack(bool succeded,StickerResponse result)
    {
        if (!succeded)
        {
            ShowStickerBookContent();
            return;
        }
        Debug.Log("check ing "+ result.succeeded);
     
        if (result.succeeded)
        {
            PopUpController.ShowLoading(false);
            
            StickerData = result.result.list;
            
            for (int i = 0; i < result.result.count; i++)
            {
                
                Debug.Log("check ing 112312"+ result.succeeded);
                var locStikcer = Instantiate(this.sticker, content);

                locStikcer.stickerData = StickerData[i];
                locStikcer.SetStickerSprite();
                locStikcer.GetDrawingUI(this);
                stickersImages.Add(locStikcer);
            }
            Debug.Log("check ing 122"+ result.succeeded);
        }
    }

    public void OnClick_StikcerSelection( Stickers.List _stickerSelected)
    {
        
        if (selectedStickers < 5)
        {
            //selectedStickers++;
            SelectedStickerData.Add(_stickerSelected);
        }

        if (selectedStickers > 0)
        {
            completionButton.enabled = true;
            completionButton.image.sprite = yellowSprite;
        }
    }

    public void RemoveStickerSelection(Stickers.List _sticker)
    {
        
        //selectedStickers--;
        SelectedStickerData.Remove(_sticker);
        if (selectedStickers < 1)
        {
            completionButton.enabled = false;
            completionButton.image.sprite = graySprite;
        }
        
    }
    
    
    public override void AddListener()
    {
        base.AddListener();
        backButton.onClick.AddListener(OnClickOnBack);
        completionButton.onClick.AddListener(OnClick_Completion);
        rightButton.onClick.AddListener(OnClickRightButton);
        leftButton.onClick.AddListener(OnClickLeftButton);
    }

    public override void RemoveListener()
    {
        base.RemoveListener();
        backButton.onClick.RemoveListener(OnClickOnBack);
        completionButton.onClick.RemoveListener(OnClick_Completion);
        rightButton.onClick.RemoveListener(OnClickRightButton);
        leftButton.onClick.RemoveListener(OnClickLeftButton);
    }


    private void OnClick_Completion()
    {
        if (SelectedStickerData.Count > 0)
        {
            SelectedStikcerData.SelectedStickerData = SelectedStickerData;
            DrawingData.DrawingType = DrawingType.PurpleMyBook;
            SceneManager.LoadScene(2, LoadSceneMode.Additive);
        }
    }

   

    public void OnClickOnBack()
    {       
        SoundFxManager.PlaySfx?.Invoke(ClipEnum.Popup);
        CustomEvent.EmitEvent(EventEnum.ChangeState,UIEnums.MyScreenPage);
    }
    public void OnClickRightButton()
    {
        if (scrollRect.horizontalNormalizedPosition <= 1f)
        {
            scrollRect.horizontalNormalizedPosition += speed;
            SoundFxManager.PlaySfx?.Invoke(ClipEnum.Whoosh);
        }
    }

    public void OnClickLeftButton()
    {
        if (scrollRect.horizontalNormalizedPosition >= 0f)
        {
            scrollRect.horizontalNormalizedPosition -= speed;
            SoundFxManager.PlaySfx?.Invoke(ClipEnum.Whoosh);
        }
        
    }
}

public static class SelectedStikcerData
{
    public static  List<Stickers.List> SelectedStickerData = new ();
}
