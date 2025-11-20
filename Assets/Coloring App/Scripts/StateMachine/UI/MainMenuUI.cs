using System;
using System.Collections;
using System.Collections.Generic;
using Coloring_App.Scripts.StateMachine.Enums;
using Event;
using StateMachine;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class MainMenuUI : UIBase
{
    [SerializeField] private UIEnums stateEnum;
    [FormerlySerializedAs("orangeBox")] [SerializeField] private Button OkMan;
    [FormerlySerializedAs("blueBox")] [SerializeField] private Button character;
    [FormerlySerializedAs("villianFairyTale")] [SerializeField] private Button villianFairytale;
    [FormerlySerializedAs("lastBlueBox")] [SerializeField] private Button LetterColoring;
    [FormerlySerializedAs("greenTrainBox")] [SerializeField] private Button songSongToonVideo;
     [SerializeField] private Button songSongColoringToon;
    [SerializeField] private UnlockTrain unlockTrain;
    [SerializeField] private Image[] Shadows;
    [SerializeField] private Button pinkBox;
    [SerializeField] private Button greenBox;
    [SerializeField] private Button myPagebutton;
    
    [SerializeField] private Button settingButton;
    [SerializeField] private Button downloadButton;
    [SerializeField] private Button starButton;
    private bool hasKeyLanguage;
    private int selectedLanguage;
    private bool hasKeyToken;
    private string token;
    public override void InitializeUIState()
    {
        base.InitializeUIState();
        CastEnum(stateEnum);
    }

    

    public override void Setup()
    {
        base.Setup();
        (hasKeyToken,token) = PlayerPerfHandler.GetString(PlayerPerfKey.LoginToken);
        (hasKeyLanguage, selectedLanguage) = PlayerPerfHandler.GetInt(PlayerPerfKey.ChooseLanguage);
        if (hasKeyToken)
        {
            unlockTrain.Unlock();
        }
        else
        {
            unlockTrain.Lock();
        }

        SetOkManShadow();
        Debug.Log($"latest language = {GameData.language}");
    }

    public void SetOkManShadow()
    {
        if (GameData.language == Language.English)
        {
            foreach (var shadow in Shadows)
            {
                shadow.enabled = true;
            }
        }
        else
        {
            foreach (var shadow in Shadows)
            {
                shadow.enabled = false;
            }
        }
    }


    public override void AddListener()
    {
        base.AddListener();
        OkMan.onClick.AddListener(ShowOKManSeasons);
        character.onClick.AddListener((() => ShowListOfDrawing(CharacterType.ColouringGame) ));
        LetterColoring.onClick.AddListener(OnClickLetterColoringPage);
        songSongToonVideo.onClick.AddListener(OnClickSongSongToonVideo);
        myPagebutton.onClick.AddListener(OnClickMyPageButton);
        settingButton.onClick.AddListener(OnClickSettingButton);
        villianFairytale.onClick.AddListener(OnClickVillianFairyTaleButton);
        // songSongColoringToon.onClick.AddListener((() => ShowListOfSongSongColoring(CharacterType.SangSangToon)));
        songSongColoringToon.onClick.AddListener(OnClickSangSAngColoringButton);
        downloadButton.onClick.AddListener(OnClickOnDownloadButton);
        starButton.onClick.AddListener(OnClickOnStarButton);
    }

    private void ShowOKManSeasons()
    {
      //  var isLogged = PlayerPerfHandler.GetString(PlayerPerfKey.LoginToken);
        
        if (hasKeyLanguage)
        {
            Debug.Log(selectedLanguage);
            LanguageHandler.SetLanguage(selectedLanguage);
        }

        
        CustomEvent.EmitEvent(EventEnum.ChangeState, UIEnums.OkManSeason);
        
    }

    private void ShowListOfDrawing(CharacterType characterType)
    {
        var isLogged = PlayerPerfHandler.GetString(PlayerPerfKey.LoginToken);
        var (hasKey, data) = PlayerPerfHandler.GetInt(PlayerPerfKey.ChooseLanguage);
        if (hasKey)
        {
            Debug.Log(data);
            LanguageHandler.SetLanguage(data);
        }

       
            DrawingData.currentType = characterType;
            CustomEvent.EmitEvent(EventEnum.ChangeState, UIEnums.DrawingSelection);
        
            
    }

  



    /*public void ShowListOfSongSongColoring(CharacterType sangSangToon)
    {
        var isLogged = PlayerPerfHandler.GetString(PlayerPerfKey.LoginToken);
        var (hasKey, data) = PlayerPerfHandler.GetInt(PlayerPerfKey.ChooseLanguage);
        if (hasKey)
        {
            Debug.Log(data);
            LanguageHandler.SetLanguage(data);
        }

        if (isLogged.hasKey)
        {
            DrawingData.currentType = sangSangToon;
            CustomEvent.EmitEvent(EventEnum.ChangeState, UIEnums.DrawingSelection);
        }

        else
        {
            if (GameData.language == Language.English)
            {
                PopUpController.OnShowLoginPopUp("You are not logged in");
            }

            else
            {
                PopUpController.OnShowLoginPopUp("로그인하지 않았습니다.");
            }
        } 
    }*/


    public void OnClickSangSAngColoringButton()
    {
        
        var isLogged = PlayerPerfHandler.GetString(PlayerPerfKey.LoginToken);
        var (hasKey, data) = PlayerPerfHandler.GetInt(PlayerPerfKey.ChooseLanguage);
        if (hasKey)
        {
            Debug.Log(data);
            LanguageHandler.SetLanguage(data);
        }
        
      

        if (isLogged.hasKey)
        {
           
            CustomEvent.EmitEvent(EventEnum.ChangeState,UIEnums.SangSangColoring);

        }

        else
        {
            // if (GameData.language == Language.English)
            // {
            //     PopUpController.OnShowLoginPopUp("로그인하지 않았습니다.");
            // }
            //
            // else
            // {
            //     PopUpController.OnShowLoginPopUp("로그인하지 않았습니다.");
            // }
        }
      //  CustomEvent.EmitEvent(EventEnum.ChangeState, UIEnums.SangSangColoring);
    }
    

    public override void RemoveListener()
    {
        base.RemoveListener();
        OkMan.onClick.RemoveAllListeners();
        character.onClick.RemoveAllListeners();
        LetterColoring.onClick.RemoveListener(OnClickLetterColoringPage);
        songSongToonVideo.onClick.RemoveListener(OnClickSongSongToonVideo);
        myPagebutton.onClick.RemoveListener(OnClickMyPageButton);
        settingButton.onClick.RemoveListener(OnClickSettingButton);
       // songSongColoringToon.onClick.RemoveAllListeners();
       songSongColoringToon.onClick.RemoveListener(OnClickSangSAngColoringButton);
       villianFairytale.onClick.RemoveListener(OnClickVillianFairyTaleButton);
       downloadButton.onClick.RemoveListener(OnClickOnDownloadButton);
       starButton.onClick.RemoveListener(OnClickOnStarButton);
    }

    public void OnClickMyPageButton()
    {
        SoundFxManager.PlaySfx?.Invoke(ClipEnum.ButtonClick);
        CustomEvent.EmitEvent(EventEnum.ChangeState,UIEnums.MyScreenPage);
    }
    
    public void OnClickSettingButton()
    {
        CustomEvent.EmitEvent(EventEnum.ChangeState,UIEnums.Setting);
    }

    public void OnClickLetterColoringPage()
    {
        var isLogged = PlayerPerfHandler.GetString(PlayerPerfKey.LoginToken);
        var (hasKey, data) = PlayerPerfHandler.GetInt(PlayerPerfKey.ChooseLanguage);
        if (hasKey)
        {
            Debug.Log(data);
            LanguageHandler.SetLanguage(data);
        }

        CustomEvent.EmitEvent(EventEnum.ChangeState,UIEnums.LetterColoring);
        /*if (isLogged.hasKey)
        {
           

        }

        else
        {
            if (GameData.language == Language.English)
            {
                PopUpController.OnShowLoginPopUp("You are not logged in");
            }

            else
            {
                PopUpController.OnShowLoginPopUp("로그인하지 않았습니다.");
            }
        }*/
    }
    
    public void OnClickSongSongToonVideo()
    {
      //  PopUpController.ShowLoading(true);
       // var isLogged = PlayerPerfHandler.GetString(PlayerPerfKey.LoginToken);
        var (hasKey, data) = PlayerPerfHandler.GetInt(PlayerPerfKey.ChooseLanguage);
        if (hasKey)
        {
            Debug.Log(data);
            LanguageHandler.SetLanguage(data);
        }

        
            CustomEvent.EmitEvent(EventEnum.ChangeState,UIEnums.SongSongToonVideoScreen);
            GetVideoAPI.PlayVideo(GetVideoCallBack);
        
    }

    public void OnClickVillianFairyTaleButton()
    {
        
        var isLogged = PlayerPerfHandler.GetString(PlayerPerfKey.LoginToken);
        var (hasKey, data) = PlayerPerfHandler.GetInt(PlayerPerfKey.ChooseLanguage);
        if (hasKey)
        {
            Debug.Log(data);
            LanguageHandler.SetLanguage(data);
        }

        CustomEvent.EmitEvent(EventEnum.ChangeState, UIEnums.VillianFairyTale);
        /*if (isLogged.hasKey)
        {
           
         
        } else
        {
            if (GameData.language == Language.English)
            {
                PopUpController.OnShowLoginPopUp("You are not logged in");
            }

            else
            {
                PopUpController.OnShowLoginPopUp("로그인하지 않았습니다.");
            }
        }*/
        
      //  CustomEvent.EmitEvent(EventEnum.ChangeState,UIEnums.VillianFairyTale);
    }


    public void GetVideoCallBack(bool isSucces,VideoPlayerResponse response)
    {
        if (!isSucces)
        { 
            GetVideoAPI.PlayVideo(GetVideoCallBack);
            return;
        }
        if (response.succeeded)
        {
          //  PopUpController.ShowLoading(false);
            Debug.Log("msg : " + response.ResponseMessage);
            GameData.videoPlayerResponse = response;
        }
    }

    public void OnClickOnDownloadButton()
    {
        SoundFxManager.PlaySfx?.Invoke(ClipEnum.ButtonClick);
        PopUpController.OnOpenPDFDownloadPopUp();
        
        /*if (GameData.language==Language.English)
        {
            PopUpController.HandleError("이 기능은 개발 중입니다.");
        }
        else
        {
            PopUpController.HandleError("이 기능은 개발 중입니다.");
        }*/
    }
    
    public void OnClickOnStarButton()
    {

        SoundFxManager.PlaySfx?.Invoke(ClipEnum.ButtonClick);
        if (GameData.UserData.boostUpUserReg.Equals("Pending"))
        {
            CustomEvent.EmitEvent(EventEnum.ChangeState,UIEnums.AddUserDetail);
        }
        else
        {
            CustomEvent.EmitEvent(EventEnum.ChangeState,UIEnums.BoostUp);
            
        }

        
    }
}
