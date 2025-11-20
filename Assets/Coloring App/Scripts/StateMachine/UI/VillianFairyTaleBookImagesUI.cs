using System;
using System.Collections;
using System.Collections.Generic;
using Coloring_App.Scripts.StateMachine.Enums;
using Drawing.SaveDrawing;
using Event;
using StateMachine;
using UnityEngine;
using UnityEngine.UI;

public class VillianFairyTaleBookImagesUI : UIBase
{
    [SerializeField] private UIEnums stateEnum;
    [SerializeField] private Button backButton;
    [SerializeField] private Button downloadButton;
    [SerializeField] private Button shareButton;
    [SerializeField] private GameObject sharePopUp;

    [SerializeField] private Button talkShareButton,
                                    linkShareButton,
                                    closePopupButton;
    
  

    public BookPdfEnum bookPdfEnum;

    public override void InitializeUIState()
    {
        base.InitializeUIState();
        CastEnum(stateEnum);
    }

    public override void Setup()
    {
        base.Setup();
        bookPdfEnum = BookPdfEnum.None;
    }

    public override void AddListener()
    {
        base.AddListener();
        backButton.onClick.AddListener(OnClickOnBackButton);
        downloadButton.onClick.AddListener(OnClickDownloadButton);
        shareButton.onClick.AddListener(OnClickShareButton);
        talkShareButton.onClick.AddListener(OnClickShareLink);
        linkShareButton.onClick.AddListener(OnClickCopyLink);
        closePopupButton.onClick.AddListener((() => sharePopUp.SetActive(false)));
    }

    public override void RemoveListener()
    {
        base.RemoveListener();
        backButton.onClick.RemoveAllListeners();
        downloadButton.onClick.RemoveListener(OnClickDownloadButton);
        shareButton.onClick.RemoveListener(OnClickShareButton);
        talkShareButton.onClick.RemoveListener(OnClickShareLink);
        linkShareButton.onClick.RemoveListener(OnClickCopyLink);
        closePopupButton.onClick.RemoveAllListeners();
    }
    
    private void OnClickOnBackButton()
    {
        CustomEvent.EmitEvent(EventEnum.ChangeState,UIEnums.VillianFairyTale);
        SoundFxManager.PlaySfx?.Invoke(ClipEnum.ButtonClick);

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
                    //message = "Check out the Villain Fairy Tale pages";
                }
                else
                {
                    //message = "악당 동화 페이지를 확인하세요";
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


    public void OnClickDownloadButton()
    {

        bookPdfEnum = BookPdfEnum.DownloadPdf;
        DownloadPdfApi(CharacterType.VillianFairyTaleBook);
        
        // string msgKor = "이 기능은 개발 중입니다.";
        // string msgEng = "This feature is under development.";
        //     PopUpController.HandleError(msgKor,msgEng);
        SoundFxManager.PlaySfx?.Invoke(ClipEnum.ButtonClick);

    }

    public void OnClickShareButton()
    {
       
       sharePopUp.SetActive(true);

    }

    public void OnClickShareLink()
    {
        bookPdfEnum = BookPdfEnum.SharePdf;
        DownloadPdfApi(CharacterType.VillianFairyTaleBook);
        SoundFxManager.PlaySfx?.Invoke(ClipEnum.ButtonClick);
        //new NativeShare().SetText("Check this out").Share();
    }

    public void OnClickCopyLink()
    {
        bookPdfEnum = BookPdfEnum.CopyPdfLink;
        DownloadPdfApi(CharacterType.VillianFairyTaleBook);
        SoundFxManager.PlaySfx?.Invoke(ClipEnum.ButtonClick);
    }
    

   
    
    
}

