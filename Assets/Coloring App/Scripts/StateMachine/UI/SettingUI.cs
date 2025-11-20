using System;
using System.Collections;
using System.Collections.Generic;
using Event;
using StateMachine;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

public class SettingUI : UIBase
{
    [SerializeField] private UIEnums stateEnum;
    [SerializeField] private Button langButton;
    [SerializeField] private Button backButton;
    [SerializeField] private Button musicButton;
    [SerializeField] private Button soundButton;
    [SerializeField] private Button talkButton;
    
    [SerializeField] private Button changePasswordButton;
    [SerializeField] private Button sessionButton; // Quit button
    [SerializeField] private Sprite engButton;
    [SerializeField] private Sprite korButton;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioSource soundEffectSource;
    [SerializeField] private bool isOn = true;
    
    [SerializeField] private bool isSoundOn = true;

    [SerializeField] private Sprite musicOffIcon;
    [SerializeField] private Sprite musicOnIcon;
    
    [SerializeField] private Sprite soundOffIcon;
    [SerializeField] private Sprite soundOnIcon;
    
    
    [SerializeField] private Text emailText;

    [SerializeField] private Locale koreanLocale;
    [SerializeField] private Locale englishLocale;

    [SerializeField] private SavedImagesUI stickerBookUI;

    //[SerializeField] private Outline langOutline;
    //[SerializeField] private Color blueOutline;
    //[SerializeField] private Color orangeOutline;

    public override void InitializeUIState()
    {
        base.InitializeUIState();
        CastEnum(stateEnum);
    }

    public override void Setup()
    {
        base.Setup();
       // langOutline.effectColor = GameData.language == Language.English ? blueOutline : orangeOutline;
    }


    public override void AddListener()
    {
        base.AddListener();
        langButton.onClick.AddListener(OnClickLangButton);
        backButton.onClick.AddListener(OnClickOnBackButton);
      
        changePasswordButton.onClick.AddListener(OnClickChangePasswordButton);
        musicButton.onClick.AddListener(OnClickMusicButton);
        soundButton.onClick.AddListener(OnClickSoundButton);
        talkButton.onClick.AddListener(OnClickTalkButton);
        sessionButton.onClick.AddListener(OnClickSessionButton);
        //quitButton.onClick.AddListener(OnClickYesButton);
        SetEmailText();
    }

    public override void RemoveListener()
    {
        base.RemoveListener();
        langButton.onClick.RemoveListener(OnClickLangButton);
        backButton.onClick.RemoveListener(OnClickOnBackButton);
        
        changePasswordButton.onClick.RemoveListener(OnClickChangePasswordButton);
        musicButton.onClick.RemoveListener(OnClickMusicButton);
        soundButton.onClick.RemoveListener(OnClickSoundButton);
        talkButton.onClick.RemoveListener(OnClickTalkButton);
        sessionButton.onClick.RemoveListener(OnClickSessionButton);
        //quitButton.onClick.RemoveListener(OnClickYesButton);

    }

    private void SetEmailText()
    {
        var emailPref = PlayerPerfHandler.GetString(PlayerPerfKey.UserMail);
        if (emailPref.hasKey)
        {
            emailText.text = emailPref.data;
        }
    }

    public void OnClickLangButton()
    {
        if (LocalizationSettings.SelectedLocale == englishLocale)
        {
            LocalizationSettings.Instance.SetSelectedLocale(koreanLocale);
            GameData.language = Language.Korean;
            //langButton.image.sprite = korButton;
        }
        else if (LocalizationSettings.SelectedLocale == koreanLocale)
        {
            LocalizationSettings.Instance.SetSelectedLocale(englishLocale);
            GameData.language = Language.English;
            //langButton.image.sprite = engButton;
        }
        
        //langOutline.effectColor = GameData.language == Language.English ? blueOutline : orangeOutline;
        stickerBookUI.ClearPrefabs();
        GameData.characterStickerData = null;
        GameData.currentStickerDrawingID = String.Empty;
        Debug.Log("Selected locale == "+LocalizationSettings.SelectedLocale);
       // var loc= LocalizationSettings.SelectedLocale;
       // LanguageHandler.ChangeLanguage(loc);
       // if (GameData.language == Language.English)
       // {
       //     langButton.image.sprite = engButton;
       // }
       //
       // else
       // {
       //     langButton.image.sprite = korButton;
       // }
       SoundFxManager.PlaySfx?.Invoke(ClipEnum.Whoosh);
    }

    public void OnClickOnBackButton()
    {
        SoundFxManager.PlaySfx?.Invoke(ClipEnum.ButtonClick);

        if (GameData.UserData == null)
        {
            CustomEvent.EmitEvent(EventEnum.ChangeState, UIEnums.Signup);
        }
        else
        {
            CustomEvent.EmitEvent(EventEnum.ChangeState, UIEnums.MainMenu);
        }
        // CustomEvent.EmitEvent(EventEnum.PreviousState);
    }
    public void OnClickTalkButton()
    {
       
        Application.OpenURL("https://pf.kakao.com/_xnpxoxfxj/chat");
        // new NativeShare().SetText("Test").Share();
        /*if (GameData.language==Language.English)
        {
            PopUpController.HandleError("이 기능은 개발 중입니다.");
        }
        else
        {
            PopUpController.HandleError("이 기능은 개발 중입니다.");
        }*/
    }
    
    public void OnClickSoundButton()
    {
        if (isSoundOn)
        {
            soundEffectSource.volume = 0f;
            //soundEffectSource.Stop();
            soundButton.image.sprite = soundOffIcon;
            isSoundOn = false;
        }
        else
        {
            //soundEffectSource.Play();
            soundEffectSource.volume = 1f;
            soundButton.image.sprite = soundOnIcon;
            isSoundOn = true;
        }
    }
    
    public void OnClickMusicButton()
    {
        if (isOn)
        {
            GameData.isMusicMuted = true;
            audioSource.Stop();
            musicButton.image.sprite = musicOffIcon;
            isOn = false;
        }
        else
        {
            GameData.isMusicMuted = false;
            audioSource.Play();
            musicButton.image.sprite = musicOnIcon;
            isOn = true;
        }
    }
    
    public void OnClickChangePasswordButton()
    {
        SoundFxManager.PlaySfx?.Invoke(ClipEnum.ButtonClick);
        CustomEvent.EmitEvent(EventEnum.ChangeState,UIEnums.ChangePassword);
    }
    
    public void OnClickSessionButton()
    {
        SoundFxManager.PlaySfx?.Invoke(ClipEnum.ButtonClick);
        CustomEvent.EmitEvent(EventEnum.ChangeState,UIEnums.DeleteAccount);       
    }

    public void OnClickYesButton()
    {
        SoundFxManager.PlaySfx?.Invoke(ClipEnum.ButtonClick);
        PopUpController.OnClickQuitButton();
    }
}
