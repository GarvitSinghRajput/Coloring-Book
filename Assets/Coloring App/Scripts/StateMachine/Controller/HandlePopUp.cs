using System;
using System.Collections;
using System.Collections.Generic;
using IndieStudio.DrawingAndColoring.Logic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HandlePopUp : MonoBehaviour
{

    [SerializeField] private GameManager gameManager;

    public GameManager GameManager => gameManager;
    [SerializeField]private GameObject notiFyPopUp;
    [SerializeField]private GameObject colorPopUp;

    [SerializeField] private GameObject noticePopUp;
    [SerializeField] private GameObject deletePopUp;
    [SerializeField] private ConfirmDialog confirmDialog;

    [SerializeField] private GameObject loadingPopUp;
    
    [SerializeField] private GameObject warningPopUp;
    [SerializeField] private Text warningtext;

    [SerializeField] private Button crossButton;
    [SerializeField] private Button clossButton;
    
    [SerializeField] private GameObject savePopup;
    [SerializeField] private Text savePopupText;

    [SerializeField] private GameObject infoPopup;
    [SerializeField] private Image cardImage;
    [SerializeField] private Button infoCloseButton;

    private void OnEnable()
    {
        crossButton.onClick.AddListener(WarnPopUpClose);
        clossButton.onClick.AddListener(WarnPopUpClose);
        infoCloseButton.onClick.AddListener((() => infoPopup.SetActive(false)));
    }

    private void OnDisable()
    {
        crossButton.onClick.RemoveListener(WarnPopUpClose);
        clossButton.onClick.RemoveListener(WarnPopUpClose);
        infoCloseButton.onClick.RemoveAllListeners();
    }

    public void ShowCardInfo(Sprite cardIcon)
    {
        NotifyClose();
        ColorPopUpOff();
        infoPopup.SetActive(true);
        cardImage.sprite = cardIcon;
    }

    public void WarnPopUpOpen(string text)
    {
        gameManager.ToggleTextHolders(false);
        warningPopUp.SetActive(true);
        warningtext.text = text;
    }
    
    public void WarnPopUpClose()
    {
        gameManager.ToggleTextHolders(true);
        warningPopUp.SetActive(false);
        warningtext.text = string.Empty;
    }

    public void ShowSavePopup(string _message)
    {
        gameManager.ToggleTextHolders(false);
        savePopup.SetActive(true);
        savePopupText.text = _message;
    }

    public void DisableSavePopup()
    {
        gameManager.ToggleTextHolders(true);
        savePopup.SetActive(false);
        savePopupText.text = string.Empty;
    }
    
    public void NotifyOpen()
    {
        gameManager.ToggleTextHolders(false);
        notiFyPopUp.SetActive(true);
    }

    public void ColorPopUpOn()
    {
        gameManager.ToggleTextHolders(false);
        colorPopUp.SetActive(true);
    }
    
    public void ColorPopUpOff()
    {
        gameManager.ToggleTextHolders(true);
        colorPopUp.SetActive(false);
    }

    public void NotifyClose()
    {
        gameManager.ToggleTextHolders(true);
        notiFyPopUp.SetActive(false);
    }

    public void OpenNoticePopUp()
    {
        gameManager.ToggleTextHolders(false);
        noticePopUp.SetActive(true);
    }

    public void CloseNoticePopUp()
    {
        gameManager.ToggleTextHolders(true);
        noticePopUp.SetActive(false);
    }
    
    public void OpenDeletePopUp()
    {
        deletePopUp.SetActive(true);
        confirmDialog.Show();
    }

    public void CloseDeletePopUp()
    {
        deletePopUp.SetActive(false);
        confirmDialog.Hide();
    }

    public void ShowLoadingPopUp(bool active)
    {
        
        loadingPopUp.SetActive(active);
    }


}


