using System;
using System.Collections;
using System.Collections.Generic;
using Coloring_App.Scripts.StateMachine.Enums;
using Drawing.SaveDrawing;
using Event;
using StateMachine;
using UnityEngine;
using UnityEngine.UI;

public class VillianFairyTaleRabitLiverStoryUI : UIBase
{
    [SerializeField] private UIEnums stateEnum;
    [SerializeField] private Button backButton;
    [SerializeField] private Button shareButton;
    [SerializeField] private Button pdfButton;
    [SerializeField] private Button talkShareButton;
    [SerializeField] private Button copyLinkButton;
    [SerializeField] private Button popupCloseButton;
    [SerializeField] private GameObject sharePivot;
    [SerializeField] private BookPdfEnum bookPdfEnum;
    public override void InitializeUIState()
    {
        base.InitializeUIState();
        CastEnum(stateEnum);
    }

    public override void Setup()
    {
        base.Setup();
        sharePivot.SetActive(false);
        bookPdfEnum = BookPdfEnum.None;
    }

    public override void AddListener()
    {
        base.AddListener();
        backButton.onClick.AddListener(OnClickBackButton);
        shareButton.onClick.AddListener(OnClickShareButton);
        pdfButton.onClick.AddListener(OnClickPdfButton);
        talkShareButton.onClick.AddListener(OnClickTalkShareButton);
        copyLinkButton.onClick.AddListener(OnClickCopyLinkButton);
        popupCloseButton.onClick.AddListener(OnClick_PopupClose);
        
    }

    public override void RemoveListener()
    {
        base.RemoveListener();
        backButton.onClick.RemoveListener(OnClickBackButton);
        shareButton.onClick.RemoveListener(OnClickShareButton);
        pdfButton.onClick.RemoveListener(OnClickPdfButton);
        talkShareButton.onClick.RemoveListener(OnClickTalkShareButton);
        copyLinkButton.onClick.RemoveListener(OnClickCopyLinkButton);
        popupCloseButton.onClick.RemoveListener(OnClick_PopupClose);
    }

    private void OnClick_PopupClose()
    {
        sharePivot.SetActive(false);
    }

    public void OnClickBackButton()
    {
        CustomEvent.EmitEvent(EventEnum.ChangeState, UIEnums.MainMenu);
    }

    public void OnClickPdfButton()
    {
        bookPdfEnum = BookPdfEnum.DownloadPdf;
        DownloadPdfApi(CharacterType.VillianFairyTaleBook);
        SoundFxManager.PlaySfx?.Invoke(ClipEnum.ButtonClick);
    }

    private void OnClickTalkShareButton()
    {
        bookPdfEnum = BookPdfEnum.SharePdf;
        DownloadPdfApi(CharacterType.VillianFairyTaleBook);
        SoundFxManager.PlaySfx?.Invoke(ClipEnum.ButtonClick);
    }

    private void OnClickCopyLinkButton()
    {
        bookPdfEnum = BookPdfEnum.CopyPdfLink;
        DownloadPdfApi(CharacterType.VillianFairyTaleBook);
        SoundFxManager.PlaySfx?.Invoke(ClipEnum.ButtonClick);
    }

    public void OnClickShareButton()
    {
        sharePivot.SetActive(true);
        SoundFxManager.PlaySfx?.Invoke(ClipEnum.ButtonClick);
        //new NativeShare().SetText("Text").Share();
    }
     private void DownloadPdfApi(CharacterType pdfButtonCharacterType)
    {
        Debug.LogFormat("ButtonType {0}", pdfButtonCharacterType);

        PopUpController.ShowLoading(true);
        PdfDownloadSend pdfDownloadSend = new PdfDownloadSend(pdfButtonCharacterType.ToString());
        DownloadPdf.GeneratePdfUrl(pdfDownloadSend, PdfCallBack);
          
    }

    private void PdfCallBack( bool sucees, DownloadPdfResponse updateartresponse)
    {
        PopUpController.ShowLoading(false);
        if (sucees)
        {
            if (updateartresponse.succeeded)
            {
                Debug.Log("Pdf URL : "+updateartresponse.PDFgenerate);
                string message = string.Empty;
                if (GameData.language == Language.English)
                {
                    message = "Check out the Villain Fairy Tale pages";
                }
                else
                {
                    message = "악당 동화 페이지를 확인하세요";
                }
                switch (bookPdfEnum)
                {
                    case BookPdfEnum.None:
                        Debug.LogError("Book Pdf Enum is Set None");
                        break;
                    case BookPdfEnum.DownloadPdf:
                        Application.OpenURL(updateartresponse.PDFgenerate);
                        break;
                    case BookPdfEnum.SharePdf:
                       
                        new NativeShare().SetText($"{message} \n {updateartresponse.PDFgenerate}").Share();
                        break;
                    case BookPdfEnum.CopyPdfLink:
                        
                        CopyLink($"{message} \n {updateartresponse.PDFgenerate}");
                        string msgKor = "링크 클립보드에 복사됨";
                        string msgEng = "Link Copied";
                        PopUpController.HandleError(msgKor,msgEng);
                        break;
                    
                }
            }
            else
            {
                string messageKorean =  "아직 그림을 그리지 않아 다운로드할 수 없습니다.";
                string messageEnglish =  "I haven't drawn the picture yet so I can't download it.";
               
                PopUpController.HandleError(messageKorean,messageEnglish);
            }
            
            
        }
        else
        {
            string messageKorean =  "아직 그림을 그리지 않아 다운로드할 수 없습니다.";
            string messageEnglish =  "I haven't drawn the picture yet so I can't download it.";
               
            PopUpController.HandleError(messageKorean,messageEnglish);
        }
       
    }
    
    private void CopyLink(string _str)
    {
        TextEditor te = new TextEditor();
        te.text = _str;
        te.SelectAll();
        te.Copy();
    }
}
