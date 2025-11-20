using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PopUpManager 
{
    public static HandlePopUp _handlePopUp;

    public static void OnWarningPopUp(string msg)
    {
        _handlePopUp.WarnPopUpOpen(msg);
    }
    
    
    
    public static void Initialise(HandlePopUp handlePopUp)
    {
        _handlePopUp = handlePopUp;
    }
    public static void HandleNotify()
    {
        _handlePopUp.NotifyOpen();
    }

    public static void ShowInfoCard(Sprite cardImage)
    {
        _handlePopUp.ShowCardInfo(cardImage);
    }
    
    public static void HandleColorPopUp()
    {
        _handlePopUp.GameManager.ToggleTextHolders(false);
        _handlePopUp.ColorPopUpOn();
    }
    
    public static void CloseColorPopUp()
    {
        _handlePopUp.GameManager.ToggleTextHolders(true);
        _handlePopUp.ColorPopUpOff();
    }
    
    public static void CloseNotify()
    {
        _handlePopUp.GameManager.ToggleTextHolders(true);
        _handlePopUp.NotifyClose();
    }
    
    public static void OpenNoticePopUp()
    {
        _handlePopUp.GameManager.ToggleTextHolders(false);
        _handlePopUp.OpenNoticePopUp();
    }
    
    public static void CloseNoticePopUp()
    {
        _handlePopUp.GameManager.ToggleTextHolders(true);
        _handlePopUp.CloseNoticePopUp();
    }
    
    public static void HandleDeletePopUp()
    {
        _handlePopUp.GameManager.ToggleTextHolders(false);
        _handlePopUp.OpenDeletePopUp();
    }
    
    public static void CloseDeletePopUp()
    {
        _handlePopUp.GameManager.ToggleTextHolders(true);
        _handlePopUp.CloseDeletePopUp();
    }

    public static void OnShowLoading(bool active)
    {
        _handlePopUp.GameManager.ToggleTextHolders(active);
        _handlePopUp.ShowLoadingPopUp(active);
    }

    public static void ToggleTextHolders(bool activate)
    {
        _handlePopUp.GameManager.ToggleTextHolders(activate);
    }
}
