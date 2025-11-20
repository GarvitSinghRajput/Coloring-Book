using System;
using Coloring_App.Scripts.StateMachine.Enums;
using Drawing.SaveDrawing;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;


public class DownloadPopup : MonoBehaviour
{
     [SerializeField, NonReorderable] private DownloadPdfButton[] downloadPdfButtons;


     private void OnEnable()
     {
          AddButtonListeners();
     }


     private void OnDisable()
     {
          RemoveListeners();
     }

     private void RemoveListeners()
     {
          foreach (var pdfButton in downloadPdfButtons)
          {
               pdfButton.Button.onClick.RemoveAllListeners();
          }
     }

     private void AddButtonListeners()
     {
          foreach (var pdfButton in downloadPdfButtons)
          {
               
               pdfButton.Button.onClick.AddListener( (() => OpenPdfUrl(pdfButton.pdfName)));
               //pdfButton.Button.onClick.AddListener( (() => DownloadPdfApi(pdfButton.CharacterType)));
          }
     }

     private void OpenPdfUrl(string _name)
     {
          Application.OpenURL(ServiceUrl.RealBaseUrl + "Storage/coloringBookPDFs/"+_name);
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
              
               Application.OpenURL(updateartresponse.PDFgenerate);
          }
          else
          {
               string messageKorean =  "아직 그림을 그리지 않아 다운로드할 수 없습니다.";
               string messageEnglish =  "I haven't drawn the picture yet so I can't download it.";
               
               PopUpController.HandleError(/*updateartresponse.ResponseMessage*/ messageKorean,messageEnglish);
          }
       
     }
}