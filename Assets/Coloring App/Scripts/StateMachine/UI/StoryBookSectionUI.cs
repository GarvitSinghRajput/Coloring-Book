using System;
using System.Collections;
using System.Collections.Generic;
using StateMachine;
using UnityEngine;
using UnityEngine.Localization.Components;
using UnityEngine.UI;
using CustomEvent = Event.CustomEvent;

public class StoryBookSectionUI : UIBase
{
    [SerializeField] private UIEnums stateEnum;
    [SerializeField] private Button backButton;
    [SerializeField] private Button downloadButton;
    [SerializeField] private Button shareButton;
    [SerializeField] private Button talkShareButton, linkShareButton;
    [SerializeField] private Button closePopupButton;
    [SerializeField] private GameObject popupGo;

    [SerializeField] private BookTitle bookTitle;
    [SerializeField] private StoryBook story;
    [SerializeField] private Text titleTxt;
    [SerializeField] private LocalizedMonoBehaviour titleLocalized;
    private bool titleIsSet;
    public string bookID;
    
   
    
    public override void InitializeUIState()
    {
        base.InitializeUIState();
        CastEnum(stateEnum);
    }

    public override void Setup()
    {
        base.Setup();
        if (titleLocalized != null && titleTxt != null)
        {
            titleLocalized.enabled = !titleIsSet;
            titleIsSet = false;
            var title = PlayerPerfHandler.GetString(PlayerPerfKey.YellowBookTitle);
            if (title.hasKey)
            {
                SetTitle(title.data);
            }
        }
    }

    public override void AddListener()
    {
        base.AddListener();
        backButton.onClick.AddListener(OnClickBackButton);
        downloadButton.onClick.AddListener(OnClickOnDownloadButton);
        shareButton.onClick.AddListener(OnClickShareButton);
        talkShareButton.onClick.AddListener(OnClick_ShareDrawingButton);
        linkShareButton.onClick.AddListener(OnCLick_ShareLink);
        closePopupButton.onClick.AddListener(delegate { popupGo.SetActive(false); });
        
    }
    
    public override void RemoveListener()
    {
        base.RemoveListener();
        backButton.onClick.RemoveListener(OnClickBackButton);
        downloadButton.onClick.RemoveAllListeners();
        shareButton.onClick.RemoveAllListeners();
        closePopupButton.onClick.RemoveAllListeners();
        talkShareButton.onClick.RemoveAllListeners();
        linkShareButton.onClick.RemoveAllListeners();
    }

    public void SetTitle(string _msg)
    {
        if (titleLocalized != null && titleTxt != null)
        {
            titleTxt.text = _msg;
            titleIsSet = true;
            titleLocalized.enabled = !titleIsSet;
        }
    }

 
    
    private void OnClickBackButton()
    {
        if(bookTitle!=null)
            bookTitle.ResetBookId();

        if (story != null)
        {
            story.bookID = string.Empty;
        }
        SoundFxManager.PlaySfx?.Invoke(ClipEnum.ButtonClick);
        CustomEvent.EmitEvent(EventEnum.ChangeState,UIEnums.MainMenu);
    }

    public void OnClickOnDownloadButton()
    {
        GameData.StoryBookID = bookID;
        PopUpController.ShowDownload();
        SoundFxManager.PlaySfx?.Invoke(ClipEnum.Popup);
    }

    public void OnClickShareButton()
    {
        popupGo.SetActive(true);
        //PopUpController.OpenSharePopUp();
        SoundFxManager.PlaySfx?.Invoke(ClipEnum.Popup);
    }

    public void OnClick_ShareDrawingButton()
    {
        CallDownloadPdf(true);
    }

    public void OnCLick_ShareLink()
    {
        CallDownloadPdf(false);
    }

    private void CallDownloadPdf(bool isSharing)
    {
        if (string.IsNullOrEmpty(bookID))
            return;
        PopUpController.ShowLoading(true);
        DownloadBookPdfData pdfData = new(bookID);
        if (isSharing)
        {
            BooksApi.DownloadPdf(pdfData,PdfDownloadShareCallback);
        }
        else
        {
            BooksApi.DownloadPdf(pdfData,PdfDownloadCopyLinkCallback);
        }
    }

    private void PdfDownloadShareCallback(bool succeess,DownloadBookPdfResponse _response)
    {
        if (!succeess)
        {
            OnClick_ShareDrawingButton();
            return;
        }
        PopUpController.ShowLoading(false);
        if (_response.succeeded)
        {

            string linkToShare = ServiceUrl.RealBaseUrl + _response.PDFgenerate;
            string message = string.Empty;
            if (GameData.language == Language.English)
            {
                message = "Check out the coloring pages";
            }
            else
            {
                message = "읏칠읏칠 색칠놀이를 확인해주세요";
            }
            new NativeShare().SetText($"{message} \n"+linkToShare).Share();
        }
       
    }
    private void PdfDownloadCopyLinkCallback(bool success,DownloadBookPdfResponse _response)
    {
        if (!success)
        {
            OnCLick_ShareLink();
            return;
        }
        PopUpController.ShowLoading(false);
        if (_response.succeeded)
        {

            string linkToCopy = ServiceUrl.RealBaseUrl + _response.PDFgenerate;
            string message = string.Empty;
            if (GameData.language == Language.English)
            {
                message = "Check out the coloring pages";
            }
            else
            {
                message = "읏칠읏칠 색칠놀이를 확인해주세요";
            }
            CopyLink($"{message} \n"+linkToCopy);

           string msgKor = "링크 클립보드에 복사됨";
           string msgEng = "Link Copied";
           PopUpController.HandleError(msgKor,msgEng);
        }
       
    }

    private void CopyLink(string _str)
    {
        TextEditor te = new TextEditor();
        te.text = _str;
        te.SelectAll();
        te.Copy();
    }
    
    
    #region ApiCalls
    
    // public void GetAllBooks()
    // {
    //     BooksApi.BookGet(BookGetCallback);
    // }
    //
    // private void BookGetCallback(BookGetResponse _response)
    // {
    //     if (_response.succeeded)
    //     {
    //         
    //     }
    // }

    // public void CallAddBookApi()
    // {
    //     BookAddData data = new BookAddData("YellowTestBook", "YellowStory", "Yellow Data testing");
    //     BooksApi.BookAdd(data,BookAddCallback);
    // }
    // private void BookAddCallback(BookAddResponse _response)
    // {
    //     if (_response.succeeded)
    //     {
    //         
    //     }
    // }

    // public void AddBookPageApi()
    // {
    //     BookPageAddData data = new BookPageAddData(bookID,"DummyData123","dummyDataxyc");
    //     BookPageApi.BookPageAdd(data,BookPageAddCallback);
    // }
    //
    // private void BookPageAddCallback(BookPageAddResponse _response)
    // {
    //     
    // }
    //
    // public void CallGetBookPageApi()
    // {
    //     BookPageGetData pageData = new BookPageGetData(bookID);
    //     BookPageApi.BookPageGet(pageData,BookPageCallback);
    // }
    //
    // private void BookPageCallback(BookPageGetResponse _response)
    // {
    //     if (_response.succeeded)
    //     {
    //         storyBook.Pages = _response.getPages;
    //         storyBook.bookID = bookID;
    //         storyBook.UpdateLeftPage();
    //     }
    // }
    
    #endregion
    
}


