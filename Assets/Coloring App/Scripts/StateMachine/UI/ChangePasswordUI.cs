using System;
using System.Collections;
using System.Collections.Generic;
using Event;
using StateMachine;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChangePasswordUI : UIBase
{
    [SerializeField] private UIEnums stateEnum;

    [SerializeField] private TMP_InputField currentPasswordField;
    [SerializeField] private TMP_InputField newPasswordField;
    [SerializeField] private TMP_InputField confirmPasswordField;

    [SerializeField] private Button submitButton;
    [SerializeField] private Button backButton;
    
    
    public override void InitializeUIState()
    {
        base.InitializeUIState();
        CastEnum(stateEnum);
    }

    public override void AddListener()
    {
        base.AddListener();
        backButton.onClick.AddListener(OnClickOnBackButton);
        submitButton.onClick.AddListener(OnClickOnSubmitButton);
        
    }

    public override void RemoveListener()
    {
        base.RemoveListener();
        backButton.onClick.RemoveListener(OnClickOnBackButton);
        submitButton.onClick.RemoveListener(OnClickOnSubmitButton);
    }

    public void OnClickOnSubmitButton()
    {
        var oldPassword = currentPasswordField.text;
        var newPassword = newPasswordField.text;

        if (currentPasswordField.text == string.Empty || newPasswordField.text == string.Empty || confirmPasswordField.text == string.Empty)
        {
            string messageKorean = "유효한 정보를 입력하세요";
            string messageEng = "Please enter valid information";
           PopUpController.HandleError(messageKorean,messageEng);  
        }
        else if(newPasswordField.text != confirmPasswordField.text)
        {
            string messageKorean = "유효한 정보를 입력하세요";
            string messageEng = "Please enter valid information";
            PopUpController.HandleError(messageKorean,messageEng);
        }
        else
        {
            CallChangePasswordApi();
        }
    }

    private void CallChangePasswordApi()
    {
        ChangePasswordData changePasswordData = new ChangePasswordData(newPasswordField.text, currentPasswordField.text);
        ChangePasswordApi.PasswordChange(changePasswordData, ChangePasswordCallBack);
    }

    private void ChangePasswordCallBack(bool isSucces,ResponseBase data)
    {
        if (!isSucces)
        {
            CallChangePasswordApi();
            return;
        }
        if (data.succeeded)
        {
            Debug.Log("Data :- "+data.ResponseMessage);
            
            OnClickOnBackButton();
            string msgKorean = "비밀번호 변경 성공";
            string msgEnglish = "Password change successful";
            PopUpController.HandleError(msgKorean,msgEnglish);
        }
        else
        {
            Debug.Log("Data :- "+data.ResponseMessage);
            
            string msgKorean = "이전 암호가 잘못되었습니다.";
            string msgEnglish = "Old password is incorrect.";
            PopUpController.HandleError(msgKorean,msgEnglish);
        }
    }

    public void OnClickOnBackButton()
    {
        confirmPasswordField.text = string.Empty;
        currentPasswordField.text = string.Empty;
        newPasswordField.text = string.Empty;
        CustomEvent.EmitEvent(EventEnum.ChangeState,UIEnums.Setting);
    }
}