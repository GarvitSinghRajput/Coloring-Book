using System;
using System.Collections;
using System.Collections.Generic;
using Event;
using Newtonsoft.Json;
using StateMachine;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AddUserDetailUI : UIBase
{
    [SerializeField] private UIEnums stateEnum;
    
    [SerializeField] private Toggle mToggle;
    [SerializeField] private Toggle dToggle;

    [SerializeField] private TMP_InputField kidsnameInputField;
    [SerializeField] private TMP_InputField kidsAgeInputField;
    
    [SerializeField] private Button submitButton;
    [SerializeField] private Button backButton;

    private int userAge;
    private bool isSettingText;

    private bool openFromMyStory;


    public override void Setup()
    {
        base.Setup();
        kidsAgeInputField.contentType = TMP_InputField.ContentType.IntegerNumber;
        kidsAgeInputField.onValueChanged.AddListener(OnAgeValueChanged);
       
    }

    private void OnEnable()
    {
        backButton.onClick.AddListener(OnClickBackButton);
        submitButton.onClick.AddListener(OnClickSubmitButton);
    }

    private void OnDisable()
    {
        submitButton.onClick.RemoveListener(OnClickSubmitButton);
        backButton.onClick.RemoveListener(OnClickBackButton);
    }

    private void OnAgeValueChanged(string s)
    {
        Debug.Log(kidsAgeInputField.text.Length);
        var ageValue = 0;
        
        if (string.IsNullOrEmpty(s) || string.IsNullOrWhiteSpace(s)) return;

        if (kidsAgeInputField.text == "00")
        {
            kidsAgeInputField.text = string.Empty;
            return;
        }

        if (kidsAgeInputField.contentType == TMP_InputField.ContentType.IntegerNumber)
        {
            ageValue = int.Parse(s);
            userAge = ageValue;
        }
        if (ageValue >= 8)
        {
            kidsAgeInputField.contentType = TMP_InputField.ContentType.Standard;
           
            if (GameData.language == Language.English)
            {
                kidsAgeInputField.text = "elem. school";
            }
            else
            {
                kidsAgeInputField.text = "초등부";
            }
            isSettingText = true;
        }
        else if(kidsAgeInputField.text.Length < 2 && kidsAgeInputField.contentType == TMP_InputField.ContentType.Standard)
        {
            kidsAgeInputField.text = string.Empty;
            kidsAgeInputField.contentType = TMP_InputField.ContentType.IntegerNumber;
        }
        
    }

    private void CheckText(string str)
    {
        if (isSettingText)
        {
            if (GameData.language == Language.English && str == "elem. school")
            {
                isSettingText = false;
            }
            else if(GameData.language == Language.Korean && str == "초등부")
            {
                isSettingText = false;
            }
        }
    }
    

    public override void InitializeUIState()
    {
        base.InitializeUIState();
        CastEnum(stateEnum);
    }

    public override void AddListener()
    {
        base.AddListener();
        // mToggle.onValueChanged.AddListener(OnClickMToggle);
        // dToggle.onValueChanged.AddListener(OnClickDToggle);
        
        //OnClick Listeners are not being added in this method So Adding Listener in OnEnable
        
        //submitButton.onClick.AddListener(OnClickSubmitButton);
        //backButton.onClick.AddListener(OnClickBackButton);
    }

   
    public override void RemoveListener()
    {
        base.RemoveListener();
       
        submitButton.onClick.RemoveListener(OnClickSubmitButton);
        backButton.onClick.RemoveListener(OnClickBackButton);
    }

    private string kidsNameField;
    
    public void OnClickSubmitButton()
    {
      
        
        if (kidsnameInputField.text == string.Empty || kidsAgeInputField.text == string.Empty)
        {
            Debug.Log("Add Data Faild");
            string msgKor = "세부 사항을 기입하십시오";
            string msgEng = "Please Fill the details";
            PopUpController.HandleError(msgKor,msgEng);
        }
        else if( kidsAgeInputField.text == "0")
        {
            string msgKor = "연령은 0일 수 없습니다.";
            string msgEng = "Age cannot be zero";
            kidsAgeInputField.text = string.Empty;
            PopUpController.HandleError(msgKor,msgEng);
        }
        else
        {
            PopUpController.ShowLoading(true);
            CallAddUserDetalApi();
        }
    }

    private void CallAddUserDetalApi()
    {
        var parents = (mToggle.isOn) ? "mother" : "father";
        kidsNameField = kidsnameInputField.text;
        var kidsAgeField = userAge.ToString();
        UserDetailData userDetailData = new UserDetailData(parents, kidsNameField, kidsAgeField);
        AddUserDetailAPI.AddUserDetail(userDetailData, UserDetailCallBack);
    }

    public void UserDetailCallBack(bool isSucces,AddUserResponse response)
    {

        if (!isSucces)
        {
            CallAddUserDetalApi();
            return;
        }
        PopUpController.ShowLoading(false);
        if (response.succeeded)
        {
          
            Debug.Log("response" + response.ResponseMessage);
            GameData.UserData.boostUpUserReg = "Done";
            GameData.UserData.boostUpUserName = kidsNameField;
            PlayerPrefs.SetString(PlayerPerfKey.UserData, JsonConvert.SerializeObject( GameData.UserData));
            PlayerPerfHandler.Save(PlayerPerfKey.UserAge,userAge);
            kidsnameInputField.text = string.Empty;
            kidsAgeInputField.text = string.Empty;
            
            
            if (openFromMyStory)
            {
                GameData.currentBookSelected = CurrentBookSelected.MyBook;
                openFromMyStory = false;
                CustomEvent.EmitEvent(EventEnum.ChangeState,UIEnums.BoostUp);
            }
            else
            {
                CustomEvent.EmitEvent(EventEnum.ChangeState,UIEnums.BoostUp);
            }
            
            SoundFxManager.PlaySfx?.Invoke(ClipEnum.Gliss);
        }
        else
        {
            Debug.Log("response" + response.ResponseMessage);
            PopUpController.HandleError(response.ResponseMessage,response.ResponseMessage);
        }
    }

    public void OnClickBackButton()
    {
       
        Debug.Log($"GameData last state : {GameData.LastState}");
      
        kidsnameInputField.text = string.Empty;
        kidsAgeInputField.text = string.Empty;
        CustomEvent.EmitEvent(EventEnum.ChangeState, UIEnums.MainMenu);
    }

    public void ToggleOpenedFromMyStory(bool _opened)
    {
        openFromMyStory = _opened;
    }
}
