using System;
using System.Collections;
using System.Collections.Generic;
using Coloring_App.Scripts.StateMachine.Enums;
using Event;
using StateMachine;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DrawingCustomizationUI : UIBase
{
    [SerializeField] private UIEnums stateEnum;
    [SerializeField] private Button backButton;
    [SerializeField] private Image stikerImage;
    [SerializeField] private TMP_Text stikerName;
    private static StickerData stickerData;
    [SerializeField] private Button shareButton;
    [SerializeField] private Button editButton;
    [SerializeField] private Button talkButton;
    [SerializeField] private Button copyLinkButton;
    [SerializeField] private Button closePopButton;
    [SerializeField] private GameObject sharePivot;
    private static DrawingCharacterData characterData;
    private static string base64Image;
    
    private static Texture2D texture2D;
    public override void InitializeUIState()
    {
        base.InitializeUIState();
        CastEnum(stateEnum);
    }

    private void OnEnable()
    {
        stikerImage.sprite = stickerData.stickerSprite;
        stikerName.text = stickerData.stickerName;
    }

   

    public override void AddListener()
    {
        base.AddListener();
        backButton.onClick.AddListener(OnClickBackButton);
        shareButton.onClick.AddListener(OnClickShareButton);
        editButton.onClick.AddListener(OnClickEditButton);
        talkButton.onClick.AddListener(OnClickTalk);
        copyLinkButton.onClick.AddListener(OnClickCopyLink);
        closePopButton.onClick.AddListener(OnClickClosePopup);
    }

    public override void RemoveListener()
    {
        base.RemoveListener();
        backButton.onClick.RemoveListener(OnClickBackButton);
        shareButton.onClick.RemoveListener(OnClickShareButton);
        editButton.onClick.RemoveListener(OnClickEditButton);
        talkButton.onClick.RemoveAllListeners();
        copyLinkButton.onClick.RemoveAllListeners();
        closePopButton.onClick.RemoveAllListeners();
    }

    public void OnClickBackButton()
    {
        
        CustomEvent.EmitEvent(EventEnum.ChangeState,UIEnums.SavedImages);
    }

    public static  void GetStickerData(StickerData data , DrawingCharacterData charData,Texture2D _texture2D,string base64)
    {
        characterData = charData;
        stickerData = data;
        texture2D = _texture2D;
        base64Image = base64;
    }

    private void OnClickTalk()
    {
        new NativeShare().AddFile(stikerImage.sprite.texture).Share();
    }

    private void OnClickCopyLink()
    {
        PopUpController.ShowLoading(true);
        StickerPdfApi.CallStickerApi(new StickerPdfData(base64Image),HandleStickerApi);
    }

    private void HandleStickerApi(bool success, StickerPdfResponse response)
    {
        if (!success)
        {
            OnClickCopyLink();
            return;
        }

        if (response.succeeded)
        {
            string msgKor = "링크 클립보드에 복사됨";
            string msgEng = "Link Copied";
            PopUpController.HandleError(msgKor,msgEng);
            CopyLink(ServiceUrl.RealBaseUrl+response.PDFgenerate);
        }
        else
        {
            string msgKor = "서버에 연결하는 동안 발생한 오류";
            string msgEng = "Faced error connecting to server";
            PopUpController.HandleError(msgKor,msgEng);
        }
        sharePivot.SetActive(false);
        PopUpController.ShowLoading(false);
    }
    
    private void CopyLink(string _str)
    {
        TextEditor te = new TextEditor();
        te.text = _str;
        te.SelectAll();
        te.Copy();
    }

    public void OnClickShareButton()
    {
        //Debug.Log(stickerData.drawData);
        //new NativeShare().SetText("test").Share();
       // new NativeShare().AddFile(characterData.Texture2D).Share();
       sharePivot.SetActive(true);
    }

    private void OnClickClosePopup()
    {
        sharePivot.SetActive(false);
    }

    public void OnClickEditButton()
    {
        DrawingData.drawingCharacterData = characterData;
        DrawingData.drawingJsonData = stickerData.drawData;
        DrawingData.DrawingType = DrawingType.Normal;
        GameData.currentStickerDrawingID = characterData.Name;
        GameData.currentCharacterDrawingID = characterData.Name;

        GameData.returnToStickerBook = true;
        DrawingData.currentType = CharacterType.ColouringGame;
        SceneManager.LoadScene(2, LoadSceneMode.Additive);
    }

}

public class StickerData
{
    public Sprite stickerSprite;
    public string stickerName;
    public string drawData;

    public StickerData(Sprite stickerSprite, string stickerName, string _drawData)
    {
        this.stickerSprite = stickerSprite;
        this.stickerName = stickerName;
        drawData = _drawData;
    }


}
