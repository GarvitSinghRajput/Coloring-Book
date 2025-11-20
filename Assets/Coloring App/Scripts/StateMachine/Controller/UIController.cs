using System;
using System.Collections;
using System.Collections.Generic;
using Coloring_App.Scripts;
using Event;
using Newtonsoft.Json;
using RestAPI;
using StateMachine;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.Serialization;
using UnityEngine.UI;


public class UIController : StateControllerBase
{
    [SerializeField] private UIEnums startScreen;
    private readonly PinkBoxScreen _pinkBoxScreen;
    private readonly GreenScreen _greenScreen;
    private readonly OrangeBoxSreen _orangeBoxSreen;
    private readonly BlueBoxScreen _blueBoxScreen;
    private readonly MainMenuScreen _mainMenuScreen;
    private readonly OkManSeasonScreen _okManSeasonScreen;
    private readonly MyPageScreen _myPageScreen;
    private readonly SignUpScreen _signUpScreen;
    private readonly LoginScreen _loginScreen;
    private readonly SettingScreen _settingScreen;
    private readonly SavedImagesScreen _savedImagesScreen;
    private readonly MyStoryBookScreen _myStoryBookScreen;
    private readonly StoryBookScreen _storyBookScreen;
    private readonly TaleBookState _taleBookScreen;
    private readonly ChooseDrawingScreen _chooseDrawingScreen;
    private readonly FindPasswordScreen _findPasswordScreen;
    private readonly LetterColoringScreen letterColoringScreen;
    private readonly SongSongColoringScreen _songSongColoringScreen;
    private readonly SongSongToonVideoScreen songSongToonVideoScreen;
    private readonly VillianFairyTale villianFairyTale;
    private readonly SangSangColoringScreen sangColoringScreen;
    private readonly SangSangColoringImagesScreen sangSangColoringImagesScreen;
    private readonly VillianFairyTaleBookImagesScreen villianFairyTaleBookImagesScreen;
    private readonly DrawingSelection drawingSelection;
    private readonly AddUserDetail addUserDetail;
    private readonly NewBookScreen newBookScreen;
    private readonly BoostUpScreen boostUpScreen;
    private readonly ChangePasswordScreen changePassword;
    private readonly EndSessionScreen endSessionScreen;
    private readonly DrawingCustomizationScreen drawingCustomization;
    private readonly VillianFairyTaleRabitStoryScreen villianFairyTaleRabitStory;
    private readonly DeleteAccountState deleteAccountState;

    [SerializeField] private GameObject splashCanvas;

    [SerializeField] private Locale koreanLocale;
    [SerializeField] private Locale englishLocale;
    
    
    [SerializeField] private ErrorPopUp errorPop;

    [SerializeField] private DeleteLocalData deleteLocalData;
    //  [SerializeField] private HandlePopUp handlePopUp;

     [SerializeField] private bool DeletePlayerPrefs;
     [SerializeField] private Image[] Shadows;
     private void Awake()
     {
         splashCanvas.SetActive(true);
     }

     private void Start()
    {

        PopUpController.Initialise(errorPop);
        InitializeStateController();
        StartCoroutine(SetLocales());
#if UNITY_EDITOR
        if (DeletePlayerPrefs)
        {
            PlayerPrefs.DeleteAll();
        }

#endif
        deleteLocalData.DeleteColouringLocalData();
        //   PopUpManager.Initialise(handlePopUp);

        CustomEvent.AddListener<EventEnum, UIEnums>(EventEnum.ChangeState, ChangeState);
        CustomEvent.AddListener(EventEnum.PreviousState, SwitchPreviousState);
        ChangeState(GameData.LastState);
        
        var isLogged = PlayerPerfHandler.GetString(PlayerPerfKey.LoginToken);
        var (hasKey, data) = PlayerPerfHandler.GetInt(PlayerPerfKey.ChooseLanguage);
        if (hasKey)
        {
            Debug.Log(data);
            LanguageHandler.SetLanguage(data);
        }
        if (isLogged.hasKey)
        { 
            string token = PlayerPrefs.GetString(PlayerPerfKey.LoginToken);
            ApiBase.SetAuthToken(token);
            GameData.UserData = JsonConvert.DeserializeObject<LoginResponse>( PlayerPrefs.GetString(PlayerPerfKey.UserData));
            
            //Debug.Log("Token" + token);
            //Debug.Log("User age login" + GameData.UserData.boostUpUserAge);
            var userage = PlayerPerfHandler.GetInt(PlayerPerfKey.UserAge);
            if (userage.hasKey)
            {
                GameData.UserData.boostUpUserAge = userage.data.ToString();
            }
            ChangeState(UIEnums.MainMenu);
            
          

        }

        else
        {
            ChangeState(UIEnums.Login);
        }
    }
    
    private void CallStickerApproval()
    {
        
        var isApprovedOrDenied = PlayerPerfHandler.GetInt(PlayerPerfKey.BookApprovedDenied);
        if (isApprovedOrDenied.hasKey)
        {
            return;
        }
        StickerApprovalApi.StickerApproval(StickerApprovalCallback);
    }

    private void StickerApprovalCallback(bool isSucces,StickerApprovalResponse _response)
    {
        if (!isSucces)
        {
           //u-*` StickerApprovalApi.StickerApproval(StickerApprovalCallback);
            return;
        }
        if (_response.succeeded)
        {
            switch (_response.result.requestApproval)
            {
                case "NotRequested":
                {
                    
                } break;
                
                case "Approved":
                {
                    PlayerPerfHandler.Save(PlayerPerfKey.BookApprovedDenied,1);
                    PopUpController.ShowBookApproval(true);
                } break;
                
                case "Declined":
                {
                    PlayerPerfHandler.Save(PlayerPerfKey.BookApprovedDenied,1);
                    PopUpController.ShowBookRejected(true);
                }
                    break;
                case "Pending":
                {
                    PopUpController.OnBookPopUpOpen();
                } break;
            }
            
        }   
    }
    
    private void OnDestroy()
    {
        CustomEvent.RemoveListener<EventEnum, UIEnums>(EventEnum.ChangeState, ChangeState);
        CustomEvent.RemoveListener(EventEnum.PreviousState, SwitchPreviousState);
        CustomEvent.ClearAllEvents();
    }

    protected override void ChangeState<T>(T newState)
    {
        base.ChangeState(newState);
        if (!GameData.IsFromGamePlay)
        {
            GameData.PreLastState = GameData.LastState;
            GameData.LastState =  (UIEnums) Convert.ToInt32( newState);
        }
        else
        {
            GameData.IsFromGamePlay = false;
        }
    }


    protected override void AddNewState()
    {
        CreateClass(_mainMenuScreen, UIEnums.MainMenu, GetUI<MainMenuUI, UIEnums>(UIEnums.MainMenu));
        CreateClass(drawingSelection, UIEnums.DrawingSelection, GetUI<DrawingSelectionUI, UIEnums>(UIEnums.DrawingSelection));
        CreateClass(_okManSeasonScreen, UIEnums.OkManSeason, GetUI<OkManSeasonUI, UIEnums>(UIEnums.OkManSeason));
        CreateClass(_signUpScreen,UIEnums.Signup,GetUI<SignUpUI, UIEnums>(UIEnums.Signup));
        CreateClass(_loginScreen,UIEnums.Login,GetUI<LoginScreenUI, UIEnums>(UIEnums.Login));
        CreateClass(_myPageScreen, UIEnums.MyScreenPage, GetUI<MyPageUI, UIEnums>(UIEnums.MyScreenPage));
        CreateClass(_settingScreen, UIEnums.Setting, GetUI<SettingUI, UIEnums>(UIEnums.Setting));
        CreateClass(_savedImagesScreen, UIEnums.SavedImages, GetUI<SavedImagesUI, UIEnums>(UIEnums.SavedImages));

        CreateClass(_myStoryBookScreen, UIEnums.MyStoryBook, GetUI<MyStoryBookUI, UIEnums>(UIEnums.MyStoryBook));
        CreateClass(_storyBookScreen, UIEnums.StoryBook, GetUI<StoryBookSectionUI, UIEnums>(UIEnums.StoryBook));
        CreateClass(_chooseDrawingScreen, UIEnums.ChooseDrawing, GetUI<ChooseDrawingUI, UIEnums>(UIEnums.ChooseDrawing));
        CreateClass(_findPasswordScreen, UIEnums.FindPassword, GetUI<FindPasswordUI, UIEnums>(UIEnums.FindPassword));
        CreateClass(letterColoringScreen, UIEnums.LetterColoring, GetUI<LetterColoringUI, UIEnums>(UIEnums.LetterColoring));
        CreateClass(_songSongColoringScreen, UIEnums.SongSongColoringVideo, GetUI<SongSongColoringUIVideoPlayer, UIEnums>(UIEnums.SongSongColoringVideo));
        CreateClass(songSongToonVideoScreen, UIEnums.SongSongToonVideoScreen, GetUI<SongSongToonVideoSelectionUI, UIEnums>(UIEnums.SongSongToonVideoScreen));
        CreateClass(villianFairyTale, UIEnums.VillianFairyTale, GetUI<VillianFairyTaleUI, UIEnums>(UIEnums.VillianFairyTale));
        CreateClass(sangColoringScreen, UIEnums.SangSangColoring, GetUI<SangSangToonColoringUI, UIEnums>(UIEnums.SangSangColoring));
        CreateClass(sangSangColoringImagesScreen, UIEnums.SangSangToonImageSelection, GetUI<SangSangColoringImagesUI, UIEnums>(UIEnums.SangSangToonImageSelection));
        CreateClass(villianFairyTaleBookImagesScreen, UIEnums.VillianFairyTaleFilpBook, GetUI<VillianFairyTaleBookImagesUI, UIEnums>(UIEnums.VillianFairyTaleFilpBook));
        CreateClass(addUserDetail, UIEnums.AddUserDetail, GetUI<AddUserDetailUI, UIEnums>(UIEnums.AddUserDetail));
        CreateClass(newBookScreen, UIEnums.NewBookScreen, GetUI<BookScreenUI, UIEnums>(UIEnums.NewBookScreen));
        CreateClass(boostUpScreen, UIEnums.BoostUp, GetUI<BoostUpUI, UIEnums>(UIEnums.BoostUp));
        CreateClass(changePassword, UIEnums.ChangePassword, GetUI<ChangePasswordUI, UIEnums>(UIEnums.ChangePassword));
        CreateClass(endSessionScreen, UIEnums.EndSession, GetUI<EndSessionUI, UIEnums>(UIEnums.EndSession));
        CreateClass(drawingCustomization, UIEnums.DrawingCustomization, GetUI<DrawingCustomizationUI, UIEnums>(UIEnums.DrawingCustomization));
        CreateClass(_taleBookScreen, UIEnums.TaleBook, GetUI<StoryBookSectionUI, UIEnums>(UIEnums.TaleBook));
        CreateClass(villianFairyTaleRabitStory, UIEnums.VillianFairyTaleRabitStory, GetUI<VillianFairyTaleRabitLiverStoryUI, UIEnums>(UIEnums.VillianFairyTaleRabitStory));
        CreateClass(deleteAccountState, UIEnums.DeleteAccount, GetUI<DeleteAccountUI, UIEnums>(UIEnums.DeleteAccount));
        
        
    }

    private IEnumerator SetLocales()
    {
        SetLocale(englishLocale);
        yield return new WaitForSeconds(0.6f);
        SetLocale(koreanLocale);
        yield return new WaitForSeconds(0.6f); 
        SetLocale(englishLocale);
        yield return new WaitForSeconds(0.6f);
        SetLocale(koreanLocale);
        splashCanvas.SetActive(false);
        yield return new WaitForSeconds(0.5f);
        CallStickerApproval();
        SetOkManShadow();
        Debug.Log("All locale Set");
    }
    
    public void SetLocale(Locale _language)
    {
       
        if (_language == englishLocale)
        {
            GameData.language = Language.English;
        }
        else if (_language == koreanLocale)
        {
            GameData.language = Language.Korean;
        }
        
        LocalizationSettings.Instance.SetSelectedLocale(_language);
        Debug.Log("Set Selected language : "+LocalizationSettings.SelectedLocale);
       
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
    
    
}