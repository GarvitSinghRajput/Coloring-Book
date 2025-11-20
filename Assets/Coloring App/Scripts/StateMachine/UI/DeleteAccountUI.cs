using System.Collections;
using System.Collections.Generic;
using StateMachine;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Custom = Event.CustomEvent;

public class DeleteAccountUI : UIBase
{
    [SerializeField] private UIEnums stateEnum;

    [SerializeField] private Button backButton;
    [SerializeField] private Button confirmButton;

    [SerializeField] private TMP_InputField reasonInputField;
    [SerializeField] private TMP_InputField passwordInputField;
    
    
    public override void InitializeUIState()
    {
        base.InitializeUIState();
        CastEnum(stateEnum);
    }
    

    public override void AddListener()
    {
        base.AddListener();
        backButton.onClick.AddListener(OnClick_BackButton);
        confirmButton.onClick.AddListener(OnClick_SubmitButton);
    }

    public override void RemoveListener()
    {
        base.RemoveListener();
        backButton.onClick.RemoveAllListeners();
        confirmButton.onClick.RemoveAllListeners();
    }

    private void OnClick_BackButton()
    {
        reasonInputField.text = string.Empty;
        passwordInputField.text = string.Empty;
        Custom.EmitEvent(EventEnum.ChangeState, UIEnums.Setting);
    }

    private void OnClick_SubmitButton()
    {
        SoundFxManager.PlaySfx?.Invoke(ClipEnum.Negative);
       
        CallDeleteAccount();

    }

    private void CallDeleteAccount()
    {
        
        if (string.IsNullOrEmpty(reasonInputField.text) || string.IsNullOrWhiteSpace(reasonInputField.text))
        {
            string msgEng = "please give reason";
            string msgKor = "이유를 대주세요";
            PopUpController.HandleError(msgKor,msgEng);
            return;
        }
        else if (string.IsNullOrEmpty(passwordInputField.text) || string.IsNullOrWhiteSpace(passwordInputField.text))
        {
            string msgEng = "password cannot be empty";
            string msgKor = "비밀번호는 비워둘 수 없습니다.";
            PopUpController.HandleError(msgKor,msgEng);
            return;
        }
        PopUpController.ShowLoading(true);
        string reason = reasonInputField.text;
        string password = passwordInputField.text;
        var data = new DeleteAccountData(reason, password);
        DeleteAccountAPi.DeleteAccount(data,DeleteAccountCallback);
    }
    
    
    private void DeleteAccountCallback(bool isSucces,DeleteAccountResponse _response)
    {
        if (!isSucces)
        {
            PopUpController.ShowLoading(false);
            string msgKor = "서버에 연결하는 동안 오류가 발생했습니다. 다시 시도하십시오!";
            string msgEng = "We faced error connecting to server please try again!";
           PopUpController.HandleError(msgKor,msgEng);
            return;
        }
        
        if (_response.succeeded)
        {
           // PopUpController.ShowLoading(false);
            switch (_response.ResponseCode)
            {
                case 500:
                {
                    string msgEng = "Please enter correct password";
                    string msgKor = "정확한 비밀번호를 입력해주세요";
                    PopUpController.HandleError(msgKor,msgEng);
                    break;
                }
                case 200:
                {
                    string msgKor = "계정이 성공적으로 삭제되었습니다.";
                    string msgEng = "Account deleted successfully";
                    PopUpController.HandleError(msgKor,msgEng);
                    PlayerPrefs.DeleteAll();
                    Custom.EmitEvent(EventEnum.ChangeState, UIEnums.Login);
                    break;
                }
            }
        }
        else
        {
            if (_response.ResponseCode == 500)
            {
                string msgEng = "Please enter correct password";
                string msgKor = "정확한 비밀번호를 입력해주세요";
                PopUpController.HandleError(msgKor,msgEng);
            }
        }
      
        PopUpController.ShowLoading(false);
    }
}
