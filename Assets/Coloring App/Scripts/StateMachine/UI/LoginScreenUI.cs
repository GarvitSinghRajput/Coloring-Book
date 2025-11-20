using System;
using System.Collections;
using System.Collections.Generic;
using Coloring_App.Scripts;
using Event;
using Newtonsoft.Json;
using StateMachine;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LoginScreenUI : UIBase
{
    [SerializeField] private UIEnums stateEnum;
    [SerializeField] private InputField emailInputField;
    [SerializeField] private InputField passwrodInputField;
    [SerializeField] private Button loginButton;
    [SerializeField] private Button backButton;
    [SerializeField] private Button forgetPasswordButton;
    [SerializeField] private Button SignUpButton;
    [SerializeField] private Toggle autoLoginToggle;

   

    public override void InitializeUIState()
    {
        base.InitializeUIState();
        CastEnum(stateEnum);
    }

    public override void Setup()
    {
        base.Setup();
#if UNITY_EDITOR
        emailInputField.text = "devtest@gmail.com";
        passwrodInputField.text = "123456";
#endif
    }

    public override void AddListener()
    {
        loginButton.onClick.AddListener(OnClickLoginButton);
        backButton.onClick.AddListener(OnClickOnBackButton);
       forgetPasswordButton.onClick.AddListener(OnClick_ForgetPassword);
       SignUpButton.onClick.AddListener(OnClickSignUp);
    }

    public override void RemoveListener()
    {
        loginButton.onClick.RemoveListener(OnClickLoginButton);
        backButton.onClick.RemoveListener(OnClickOnBackButton);
        forgetPasswordButton.onClick.RemoveListener(OnClick_ForgetPassword);
        SignUpButton.onClick.RemoveAllListeners();
    }

    private void OnClickSignUp()
    {
        CustomEvent.EmitEvent(EventEnum.ChangeState,UIEnums.Signup);
        SoundFxManager.PlaySfx?.Invoke(ClipEnum.ButtonClick);
    }

    public void OnClickLoginButton()
    {
        if (emailInputField.text == "" && passwrodInputField.text == "")
        {
            Debug.Log("Login Failed ");
            string kor = "정확한 정보 입력 후, 다시 시도해주세요.";
            string eng = "Please enter the correct information and try again.";
            PopUpController.HandleError(kor,eng);
            return;
        }

        // Guard clause 
        PopUpController.ShowLoading(true);
        var email = emailInputField.text;
        var password = passwrodInputField.text;
        
        var nameSplited = email.Split('@');
        string name = nameSplited[0];
        
        PlayerPerfHandler.Save(PlayerPerfKey.UserName,name);
        PlayerPerfHandler.Save(PlayerPerfKey.UserMail,email);
        
        CallLoginApi();
        SoundFxManager.PlaySfx?.Invoke(ClipEnum.ButtonClick);
    }

    private void CallLoginApi()
    {
        LoginData loginData = new LoginData(emailInputField.text, passwrodInputField.text);
        LoginAPI.LoginUser(loginData, LoginCallBack);
    }

    public void LoginCallBack(bool isSucces,LoginResponse data)
    {
        if (!isSucces)
        {
            CallLoginApi();
            return;
        }
        PopUpController.ShowLoading(false);
        if (data.ResponseCode == 200)
        {
            Debug.Log("done");
            if (autoLoginToggle.isOn)
            {
                PlayerPerfHandler.Save(PlayerPerfKey.LoginToken, data.loginUser);
            }
            PlayerPerfHandler.Save(PlayerPerfKey.UserData, JsonConvert.SerializeObject(data));
            
            var msg = ServerMessageHandler.GetMessage(data.messageCode);
            GameData.UserData = data;
            if (!string.IsNullOrEmpty(data.boostUpUserAge) || !string.IsNullOrWhiteSpace(data.boostUpUserAge))
            {
                int userAge = Convert.ToInt32(data.boostUpUserAge);
                Debug.Log("This is user age = "+userAge);
                PlayerPerfHandler.Save(PlayerPerfKey.UserAge,userAge);
            }
            
            string msgKorean = "로그인했습니다.";
            string msgEnglish = "You are logged in.";
            PopUpController.HandleError(msgKorean,msgEnglish);
            CustomEvent.EmitEvent(EventEnum.ChangeState, UIEnums.MainMenu);
        }
        else
        {
            Debug.Log("faild");
            var msg = ServerMessageHandler.GetMessage(data.messageCode);

            //string msgKorean = "잘못된 이메일 또는 비밀번호에요. 정확한 정보 입력 후, 다시 시도해주세요.";
           // string msgEnglish = "Incorrect email or password. After entering the correct information, please try again.";
            //PopUpController.HandleError(msgKorean,msgEnglish);

            string text1 = GameData.language == Language.English ? "Invalid email or password." : "잘못된 이메일 또는 비밀번호에요.";
            string text2 = GameData.language == Language.English ? "Please enter the correct information and try again." : "정확한 정보 입력 후, 다시 시도해주세요.";
            PopUpController.OnShowLoginPopUp(text1,text2);
        }
    }

    public void OnClick_ForgetPassword()
    {
        CustomEvent.EmitEvent(EventEnum.ChangeState, UIEnums.FindPassword);
    }

    public void OnClickOnBackButton()
    {
        CustomEvent.EmitEvent(EventEnum.ChangeState,UIEnums.Signup);
        SoundFxManager.PlaySfx?.Invoke(ClipEnum.ButtonClick);
    }
}