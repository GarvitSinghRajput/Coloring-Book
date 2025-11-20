using System.Collections;
using System.Collections.Generic;
using Event;
using StateMachine;
using UnityEngine;
using UnityEngine.UI;

public class MyPageUI : UIBase
{
    [SerializeField] private UIEnums stateEnum;

    [SerializeField] private Button backButton;
    [SerializeField] private Button myStickerBook;
    [SerializeField] private Button yellowMyStickerBook;
    [SerializeField] private Button characterPlaying;
    [SerializeField] private Button settingButton;
    [SerializeField] private Button logoutButton;
    [SerializeField] private Text nameText;

    [SerializeField] private DeleteLocalData deleteLocalData;
    [SerializeField] private SavedImagesUI savedImagesUI;
    
    public override void Setup()
    {
        base.Setup();
      

        var name = PlayerPerfHandler.GetString(PlayerPerfKey.UserName);
        if (name.hasKey)
        {
            nameText.text = name.data;
        }
    
    }

    public override void AddListener()
    {
        backButton.onClick.AddListener(OnClickBackButton);
        myStickerBook.onClick.AddListener(OnClickOnStoryBook);
        yellowMyStickerBook.onClick.AddListener(OnClickOnYellowBookMyStickerBook);
        characterPlaying.onClick.AddListener(OnClickCharacterPlaying);
        settingButton.onClick.AddListener(OnClickOnSettingButton);
        logoutButton.onClick.AddListener(OnClickOnLogoutButton);
    }

    public override void RemoveListener()
    {
        backButton.onClick.RemoveListener(OnClickBackButton);
        myStickerBook.onClick.RemoveListener(OnClickOnStoryBook);
        yellowMyStickerBook.onClick.RemoveListener(OnClickOnYellowBookMyStickerBook);
        characterPlaying.onClick.RemoveListener(OnClickCharacterPlaying);
        settingButton.onClick.RemoveListener(OnClickOnSettingButton);
        logoutButton.onClick.RemoveListener(OnClickOnLogoutButton);
    }

    public void OnClickOnLogoutButton()
    {
        SoundFxManager.PlaySfx?.Invoke(ClipEnum.Negative);
        savedImagesUI.ClearPrefabs();
        GameData.UserData = null;
        GameData.currentCharacterDrawingID = string.Empty;
        GameData.currentStickerDrawingID = string.Empty;
        GameData.characterDrawingData = null;
        GameData.characterStickerData = null;
        deleteLocalData.DeleteColouringLocalData();
        PlayerPrefs.DeleteAll();
        CustomEvent.EmitEvent(EventEnum.ChangeState, UIEnums.Login);
    }

    private void OnClickBackButton()
    {
        CustomEvent.EmitEvent(EventEnum.ChangeState, UIEnums.MainMenu);
        SoundFxManager.PlaySfx?.Invoke(ClipEnum.ButtonClick);
    }
    
    public override void InitializeUIState()
    {
        base.InitializeUIState();
        CastEnum(stateEnum);
    }
    
    public void OnClickOnStoryBook()
    {
        CustomEvent.EmitEvent(EventEnum.ChangeState, UIEnums.SavedImages);
    }
    
    public void OnClickOnYellowBookMyStickerBook()
    {
        CustomEvent.EmitEvent(EventEnum.ChangeState, UIEnums.MyStoryBook);
    }
    
    public void OnClickCharacterPlaying()
    {
        CustomEvent.EmitEvent(EventEnum.ChangeState, UIEnums.ChooseDrawing);
    }

    public void OnClickOnSettingButton()
    {
        CustomEvent.EmitEvent(EventEnum.ChangeState,UIEnums.Setting);
        SoundFxManager.PlaySfx?.Invoke(ClipEnum.ButtonClick);
    }
}