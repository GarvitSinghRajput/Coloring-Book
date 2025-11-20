using System.Collections;
using System.Collections.Generic;
using StateMachine;
using Event;
using RestAPI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class FindPasswordUI : UIBase
{
    [SerializeField] private UIEnums stateEnum;
    [SerializeField] private GameObject findPasswordGO;
    [SerializeField] private GameObject setPasswordGO;
    [SerializeField] private Button backButton;
    [SerializeField] private Button getPasswordButton;
    [SerializeField] private Button setPasswordButton;
    [SerializeField] private InputField emailInputField;
    [SerializeField] private InputField setPasswordInputField;

    private string otp;
    
    public override void InitializeUIState()
    {
        base.InitializeUIState();
        CastEnum(stateEnum);
    }

    public override void Setup()
    {
        base.Setup();
        otp = string.Empty;
        findPasswordGO.SetActive(true);
        setPasswordGO.SetActive(false);
        emailInputField.text = string.Empty;
        setPasswordInputField.text = string.Empty;
    }

    public override void AddListener()
    {
        base.AddListener();
        backButton.onClick.AddListener(OnClickOnBackButton);
        getPasswordButton.onClick.AddListener(OnClick_GetPasswordButton);
        setPasswordButton.onClick.AddListener(OnClick_SetPasswordButton);
    }

    public override void RemoveListener()
    {
        base.RemoveListener();
        backButton.onClick.RemoveListener(OnClickOnBackButton);
        getPasswordButton.onClick.RemoveListener(OnClick_GetPasswordButton);
        setPasswordButton.onClick.RemoveListener(OnClick_SetPasswordButton);
    }

    public void OnClickOnBackButton()
    {
        SoundFxManager.PlaySfx?.Invoke(ClipEnum.ButtonClick);
        CustomEvent.EmitEvent(EventEnum.ChangeState, UIEnums.Login);
    }

    public void OnClick_GetPasswordButton()
    {
        PopUpController.ShowLoading(true);
        SoundFxManager.PlaySfx?.Invoke(ClipEnum.ButtonClick);
        ForgotPasswordAPI.ForgetPassword(new ForgetPasswordData(emailInputField.text),ForgetPasswordCallback);
    }
    
    public void OnClick_SetPasswordButton()
    {
        if (setPasswordInputField.text == string.Empty)
        {
            string msgKor = "비밀번호는 비워둘 수 없습니다!";
            string msgEng = "Password cannot be empty!";
            PopUpController.HandleError(msgKor,msgEng);
            return;
        }
        SoundFxManager.PlaySfx?.Invoke(ClipEnum.ButtonClick);
        CallForgetPasswordSetApi();
    }

    private void ForgetPasswordCallback(bool isSucces,ForgetPasswordResponse response)
    {
        if (!isSucces)
        {
            PopUpController.ShowLoading(false);
            string eng = "Error connecting to server\nPlease try again!";
            string kor = "서버에 연결하는 동안 오류가 발생했습니다.\n다시 시도하십시오!";
            PopUpController.HandleError(kor,eng);
            return;
        }

        if (response.succeeded)
        {
            //ApiBase.SetAuthToken(response.forgetPassword);
           // otp = response.otp;
           // CallVerifyOtp();
           string korMsg = "귀하의 이메일 주소로 임시 비밀번호를 보내드렸습니다";
           string engMsg = "We sent a temporary password to your email address";
           PopUpController.HandleError(korMsg,engMsg);
           Debug.Log("SENT NEW PAASWORD");
           PopUpController.ShowLoading(false);
           OnClickOnBackButton();
        }
        else
        {
            PopUpController.ShowLoading(false);
            Debug.Log($"findPW : {response.ResponseMessage}");
            string text1 = GameData.language == Language.English ? "Is this correct email address?" : "입력한 이메일 주소가 맞나요?";
            string text2 = GameData.language == Language.English ? "Please check and try again" : "정확한 정보 입력 후, 다시 시도해주세요.";
            
            
            
            PopUpController.OnShowLoginPopUp(text1,text2);
        }
    }

    private void CallVerifyOtp()
    {
        VerifyOtpApi.VerifyUser(new VerifyOtpData(otp),VerifyOtpCallback);
    }

    private void VerifyOtpCallback(bool isSucces, VerifyOtpResponse response)
    {
        if (!isSucces)
        {
           // CallVerifyOtp();
            return;
        }

            
        PopUpController.ShowLoading(false);
        if (response.succeeded)
        {
            
            findPasswordGO.SetActive(false);
            setPasswordGO.SetActive(true);
            //GameData.PreLastState = UIEnums.FindPassword;
            //go to change password screen
        }
        else
        {
            string msgKor = "비밀번호를 가져오는 중에 오류가 발생했습니다.";
            string msgEng =  "We faced error in getting password";
            PopUpController.HandleError(msgKor,msgEng);
            //false Call handle error
        }
    }

    private void CallForgetPasswordSetApi()
    {
        PopUpController.ShowLoading(true);
        ForgotPasswordAPI.SetForgetPassword(new ForgetPasswordSetData(setPasswordInputField.text),SetPasswordCallback);
    }

    private void SetPasswordCallback(bool isSuccess, ForgetPasswordSetResponse response)
    {
        if (!isSuccess)
        {
            CallForgetPasswordSetApi();
            return;
        }

        if (response.succeeded)
        {
            PopUpController.ShowLoading(false);
            string msgKor = "비밀번호가 설정되어 있습니다.";
            string msgEng = "Password is set.";
            PopUpController.HandleError(msgKor,msgEng);
            OnClickOnBackButton();
        }
    }
}
