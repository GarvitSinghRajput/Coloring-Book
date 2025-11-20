using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class PopUpController 
{
   private static ErrorPopUp _popUp;
   
   public static void Initialise(ErrorPopUp popUp)
   {
      _popUp = popUp;
   }
   public static void HandleError(string koreanMsg, string englishMsg)
   {
      if (GameData.language == Language.English)
      {
         _popUp.WarnPopUpOpen(englishMsg);
      }
      else if (GameData.language == Language.Korean)
      {
         _popUp.WarnPopUpOpen(koreanMsg);
      }
      
   }

   public static void OnApiFailed()
   {
      string msg = string.Empty;
      if (GameData.language == Language.English)
      {
         msg = "Something went wrong.";
         _popUp.WarnPopUpOpen(msg);
      }
      else if (GameData.language == Language.Korean)
      {
         msg = "문제가 발생했습니다.";
         _popUp.WarnPopUpOpen(msg);
      }
   }

   public static void CloseError()
   {
      Debug.Log("Close Error ");
      _popUp.WarnPopUpClose();
   }
   public static void ShowLoading(bool active)
   {
      _popUp.ShowLoading(active);
   }

   public static void OnShowLoginPopUp(string WarnText, string text2)
   {
      _popUp.ShowLoginPopUp(WarnText, text2);
   }

   public static void DisableLoginPopup() => _popUp.DisableLoginPopup();

   public static void OpenSharePopUp()
   {
      _popUp.ShowSharePopUp();
   }

   public static void ShowPersonalInformation()
   {
      _popUp.OnClickPersonalInformation();
   }

   public static void ShowTearmsAndConditionBlock()
   {
      _popUp.OnClickTearmsAndConditionBlock();
   }

   public static void ShowMarketingInformation()
   {
      _popUp.OnClickMarketingInformationBlock();
   }
   
   
   
   public static void ClosePersonalInformation()
   {
      _popUp.OnClosePersonalInformation();
   }

   public static void CloseTearmsAndConditionBlock()
   {
      _popUp.OnClickTearmsAndConditionBlock();
   }

   public static void CloseMarketingInformation()
   {
      _popUp.OnClickMarketingInformationBlock();
   }

   public static void ShowDownload()
   {
      _popUp.DownloadPopUp();
   }

   public static void CloseDownloadPopUp()
   {
      _popUp.ClosePopUp();
   }


   public static void OnQuitPopUpOpen()
   {
      _popUp.OnClickQuitButton();
   }

   public static void OnQuitClose()
   {
      _popUp.OnCloseQuitPopUp();
   }

   public static void OnClickQuitButton()
   {
      _popUp.OnClickQuitGameButton();
      Debug.Log("Close");
   }

   public static void OnOpenLikePopUp()
   {
      _popUp.OnClickLikePopUp();
   }

   public static void OnOpenPDFDownloadPopUp()
   {
      _popUp.OnOpenDownLoadPopUp();
   }

   public static void OnBookPopUpOpen()
   {
      _popUp.OnBookPopUpOpen();
   }

   public static void ShowBookApproval(bool _show)
   {
      _popUp.ShowBookApprovalPopup(_show);
   }
   
   public static void ShowBookRejected(bool _show)
   {
      _popUp.ShowBookRejectedPopup(_show);
   }
}