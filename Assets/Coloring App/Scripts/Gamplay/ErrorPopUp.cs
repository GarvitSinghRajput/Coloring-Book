using System;
using Event;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UI;


public class ErrorPopUp : MonoBehaviour
{
    [SerializeField]private GameObject warningPopUp;
    [SerializeField] private Text warningtext;
    [SerializeField] private GameObject loadingPanel;
    [SerializeField] private Button closeButton;
    [SerializeField] private Button corssButton;
    [SerializeField] private GameObject loggedInPopUp;
    [SerializeField] private Text logWarnText;
    [SerializeField] private Text logWarnText2;
    [SerializeField] private Button signUpButton;
    //[SerializeField] private GameObject sharePopUp;
    //[SerializeField] private Button closeSharePopUp;

    [SerializeField] private GameObject personalInformationBlock;
    [SerializeField] private GameObject tearmsAndConditionBlock;
    [SerializeField] private GameObject marketingInformation;
    
    [SerializeField] private Button close1;
    [SerializeField] private Button close2;
    [SerializeField] private Button close3;

    [SerializeField] private GameObject downloadpopUp;
    [SerializeField] private Button downloadButton;
    [SerializeField] private Button crossButton;

    [SerializeField] private GameObject quitPopUp;
    [SerializeField] private Button yesButton;
    [SerializeField] private Button quitPopUpCloseButton;
    
    
    [SerializeField] private GameObject likePopUp;

    [SerializeField] private GameObject pdfDownloadPopUp;
    [SerializeField] private Button closePdfDownloadPopUpButton;
    [SerializeField] private Button popUpButton;


    [SerializeField] private GameObject bookReviewPopUp,
                                        bookApprovedPopUp,
                                        bookRejectedPopUp;
    [SerializeField] private Button bookCloseButton,
                                    bookApprovalCloseButton,
                                    bookRejectCloseButton,
                                    bookRejectGoToStickerButton;

    
    private void OnEnable()
    {
       closeButton.onClick.AddListener(WarnPopUpClose);
       corssButton.onClick.AddListener(OnLogPopUpClose);
       signUpButton.onClick.AddListener(DisableLoginPopup);
       //closeSharePopUp.onClick.AddListener(CloseSharePopUp);
       
       close1.onClick.AddListener(OnClosePersonalInformation);
       close2.onClick.AddListener(OnCloseTearmsAndConditionBlock);
       close3.onClick.AddListener(OnCloseMarketingInformationBlock);
       crossButton.onClick.AddListener(ClosePopUp);
       quitPopUpCloseButton.onClick.AddListener(OnCloseQuitPopUp);
       closePdfDownloadPopUpButton.onClick.AddListener(OnCloseDownLoadPopUp);
       bookCloseButton.onClick.AddListener(OnBookPopUpclose);
       popUpButton.onClick.AddListener(OnClick_PDFDownload);
       bookApprovalCloseButton.onClick.AddListener(() => ShowBookApprovalPopup(false));
       bookRejectCloseButton.onClick.AddListener(() => ShowBookRejectedPopup(false));
       yesButton.onClick.AddListener(CallDeleteAccount);
       bookRejectGoToStickerButton.onClick.AddListener(() =>
       {
           bookRejectedPopUp.SetActive(false);
           CustomEvent.EmitEvent(EventEnum.ChangeState, UIEnums.SavedImages);
       }); 
    }

    private void OnDisable()
    {
        closeButton.onClick.RemoveListener(WarnPopUpClose);
        corssButton.onClick.RemoveListener(OnLogPopUpClose);
        signUpButton.onClick.RemoveListener(OnClickLoginButton);
        //closeSharePopUp.onClick.RemoveListener(CloseSharePopUp);
        
        close1.onClick.RemoveListener(OnClosePersonalInformation);
        close2.onClick.RemoveListener(OnCloseTearmsAndConditionBlock);
        close3.onClick.RemoveListener(OnCloseMarketingInformationBlock);
        crossButton.onClick.RemoveListener(ClosePopUp);
        quitPopUpCloseButton.onClick.RemoveListener(OnCloseQuitPopUp);
        closePdfDownloadPopUpButton.onClick.RemoveListener(OnCloseDownLoadPopUp);
        bookCloseButton.onClick.RemoveListener(OnBookPopUpclose);
        popUpButton.onClick.RemoveAllListeners();
        bookApprovalCloseButton.onClick.RemoveAllListeners();
        bookRejectCloseButton.onClick.RemoveAllListeners();
        bookRejectGoToStickerButton.onClick.RemoveAllListeners();
        yesButton.onClick.RemoveAllListeners();
        
    }

    private void CallDeleteAccount()
    {
        SoundFxManager.PlaySfx?.Invoke(ClipEnum.Negative);
        quitPopUp.SetActive(false);
        PopUpController.ShowLoading(true);
        
    }

  

    private void OnClick_PDFDownload()
    {
        PopUpController.ShowLoading(true);
        BooksApi.DownloadPdf(new DownloadBookPdfData(GameData.StoryBookID),PdfCallback);
    }

    private void PdfCallback(bool isSuccess,DownloadBookPdfResponse _response)
    {
        if (!isSuccess)
        {
            OnClick_PDFDownload();
            return;
        }
        PopUpController.ShowLoading(false);
        if (_response.succeeded)
        {
            ClosePopUp();
            string url = ServiceUrl.RealBaseUrl + _response.PDFgenerate;
            Application.OpenURL(url);   
        }
        else
        {
            ClosePopUp();
            
               string messageEnglish = "I haven't drawn the picture yet so I can't download it.";
               string messageKorean = "아직 그림을 그리지 않아 다운로드할 수 없습니다.";
            PopUpController.HandleError(messageKorean,messageEnglish);
        }
        
    }
    
    public void OnBookPopUpOpen()
    {
        bookReviewPopUp.SetActive(true);
    }
    
    public void OnBookPopUpclose()
    {
        bookReviewPopUp.SetActive(false);
    }

    public void ShowBookApprovalPopup(bool _show)
    {
        bookApprovedPopUp.SetActive(_show);
    }
    
    public void ShowBookRejectedPopup(bool _show)
    {
        bookRejectedPopUp.SetActive(_show);
    }
    

    public void DownloadPopUp()
    {
        downloadpopUp.SetActive(true);
    }

    public void ClosePopUp()
    {
        downloadpopUp.SetActive(false);
    }

    public void WarnPopUpOpen(string text)
    {
        warningPopUp.SetActive(true);
        warningtext.text = text;
    }

    public void WarnPopUpClose()
    {
        warningPopUp.SetActive(false);
        warningtext.text = string.Empty;
    }

    public void ShowLoading(bool active)
    {
        loadingPanel.SetActive(active);
    }

    public void ShowLoginPopUp(string text, string text2)
    {
        loggedInPopUp.SetActive(true);
        logWarnText.text = text;
        logWarnText2.text = text2;
    }

    public void DisableLoginPopup()
    {
        loggedInPopUp.SetActive(false);
        logWarnText.text = string.Empty;
        logWarnText2.text = string.Empty;
    }

    public void OnClickLoginButton()
    {
        loggedInPopUp.SetActive(false);
        logWarnText.text = String.Empty;
        CustomEvent.EmitEvent(EventEnum.ChangeState, UIEnums.Signup);
    }

    public void OnLogPopUpClose()
    {
        loggedInPopUp.SetActive(false);
        logWarnText.text = String.Empty;
    }

    public void ShowSharePopUp()
    {
   //  sharePopUp.SetActive(true);   
    }

    public void CloseSharePopUp()
    {
       // sharePopUp.SetActive(false);
    }

    public void OnClickPersonalInformation()
    {
        personalInformationBlock.SetActive(true);
    }

    public void OnClickTearmsAndConditionBlock()
    {
        tearmsAndConditionBlock.SetActive(true);
    }

    public void OnClickMarketingInformationBlock()
    {
        marketingInformation.SetActive(true);
    }
    
    
    
    public void OnClosePersonalInformation()
    {
        personalInformationBlock.SetActive(false);
    }

    public void OnCloseTearmsAndConditionBlock()
    {
        tearmsAndConditionBlock.SetActive(false);
    }

    public void OnCloseMarketingInformationBlock()
    {
        marketingInformation.SetActive(false);
    }
    
    public void OnClickQuitButton()
    {
        quitPopUp.SetActive(true);
    }

    public void OnCloseQuitPopUp()
    {
        quitPopUp.SetActive(false);
    }

    public void OnClickQuitGameButton()
    {
        Application.Quit();
    }

    public void OnClickLikePopUp()
    {
        likePopUp.SetActive(true);
    }

    public void OnCloseLikePopUp()
    {
        likePopUp.SetActive(false);
    }

    public void OnOpenDownLoadPopUp()
    {
        pdfDownloadPopUp.SetActive(true);
    }
    
    public void OnCloseDownLoadPopUp()
    {
        pdfDownloadPopUp.SetActive(false);
    }
}