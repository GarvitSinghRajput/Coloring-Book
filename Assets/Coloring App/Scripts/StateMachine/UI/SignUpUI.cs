  

#define AutoPopulate

using System;
using System.Collections;
using System.Collections.Generic;
using Event;
using StateMachine;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class SignUpUI : UIBase
{
   [SerializeField] private UIEnums stateEnum;

   [SerializeField] private Button settingButton;
   
 //  [SerializeField] private InputField nameField;
   [SerializeField] private InputField emailField;
   [SerializeField] private InputField otpField;
   [SerializeField] private InputField passwordField;
   [SerializeField] private InputField confirmPasswordField;
   [SerializeField] private Button loginButton;
   [SerializeField] private Button sendOtp;
   
   [SerializeField] private Button personalInformationButton;
   [SerializeField] private Button tearmsAndConditionButton;
   [SerializeField] private Button marketingvalueButton;
   [SerializeField] private Button backButton;

   [SerializeField] private Text verificationWarningText;
   [SerializeField] private Button submitButton;

   [Header("New")]
   
   [SerializeField] private Button nextButton;
   [SerializeField] private Text nextButtonText;
   [SerializeField] private Outline nextOutline;

   [SerializeField] private GameObject firstPage;
   [SerializeField] private GameObject secondPage;

   [SerializeField] private Toggle agreeAllToggle; 
   [SerializeField] private Toggle termsToggle; 
   [SerializeField] private Toggle privacyToggle;
   [SerializeField] private Toggle optionalToggle;
   [SerializeField] private Toggle emailToggle;
   [SerializeField] private Toggle phoneToggle;
   [SerializeField] private Toggle smsToggle;

   [SerializeField] private Sprite graySprite, yellowSprite;
   [SerializeField] private Color orangeOutlineColor, grayOutlineColor;
   
   private Action OnClickBack;
   private Action OnClickNext;
   private  string otp = string.Empty;
   private string otpInputData;

   private const string firstNextTextEng = "Next"; 
   private const string firstNextTextKor = "다음"; 
   private const string secondNextTextEng = "Finish"; 
   private const string secondNextTextKor = "완료"; 

    public override void InitializeUIState()
   {
       base.InitializeUIState();
       CastEnum(stateEnum);
   }

    public override void Setup()
    {
        base.Setup();
        firstPage.SetActive(true);
        secondPage.SetActive(false);
        nextButton.image.sprite = graySprite;
        nextButtonText.text = GameData.language == Language.English ? firstNextTextEng : firstNextTextKor;
        nextOutline.effectColor = grayOutlineColor;

        agreeAllToggle.isOn = false;
        termsToggle.isOn = false;
        privacyToggle.isOn = false;
        optionalToggle.isOn = false;
        emailToggle.isOn = false;
        phoneToggle.isOn = false;
        smsToggle.isOn = false;

    }

    private void Start()
    {
        verificationWarningText.gameObject.SetActive(false);
        otpField.characterLimit = 4;
    }


   
   public override void AddListener()
   {
       base.AddListener();

       otpInputData = string.Empty;
       sendOtp.interactable = true;
       otpField.interactable = true;
       otpField.text = string.Empty;
       emailField.text = string.Empty;
       passwordField.text = string.Empty;
       confirmPasswordField.text = string.Empty;
       
       //submitButton.onClick.AddListener(OnClickSubmitButton);
       settingButton.onClick.AddListener(OnClickOnSettingButton);
       loginButton.onClick.AddListener(OnClickOnLoginButton);
       sendOtp.onClick.AddListener(onClickSendOtpButton);
       otpField.onValueChanged.AddListener(VerifyOtp);
       emailField.onValueChanged.AddListener(OnEmailValueChanged);
       passwordField.onValueChanged.AddListener((arg0 => CheckInputFields()));
       confirmPasswordField.onValueChanged.AddListener((arg0 => CheckInputFields()));
       personalInformationButton.onClick.AddListener(OnOpenPersonalInformationButton);
       tearmsAndConditionButton.onClick.AddListener(OnOpentearmsAndConditionButton);
       marketingvalueButton.onClick.AddListener(OnClickMarketingInformationButton);
       
       
       //new 
       OnClickBack = FirstPageBackButton;
       OnClickNext = FirstPageNextButton;
       backButton.onClick.AddListener(OnClickBackButton);
       nextButton.onClick.AddListener(OnClickNextButton);
       
       agreeAllToggle.onValueChanged.AddListener(isOn =>
       {
           privacyToggle.isOn = isOn;
           termsToggle.isOn = isOn;
           optionalToggle.isOn = isOn;
           emailToggle.isOn = isOn;
           phoneToggle.isOn = isOn;
           smsToggle.isOn = isOn;
       });
       
       privacyToggle.onValueChanged.AddListener(CheckToggleCondition);
       termsToggle.onValueChanged.AddListener(CheckToggleCondition);
   }
   
   public override void RemoveListener()
   {
       base.RemoveListener();
       //submitButton.onClick.RemoveListener(OnClickSubmitButton);
       settingButton.onClick.RemoveListener(OnClickOnSettingButton);
       loginButton.onClick.RemoveListener(OnClickOnLoginButton);
       sendOtp.onClick.RemoveListener(onClickSendOtpButton);
       otpField.onValueChanged.RemoveListener(VerifyOtp);
       emailField.onValueChanged.RemoveListener(OnEmailValueChanged);
       passwordField.onValueChanged.RemoveAllListeners();
       confirmPasswordField.onValueChanged.RemoveAllListeners();
       
       personalInformationButton.onClick.RemoveListener(OnOpenPersonalInformationButton);
       tearmsAndConditionButton.onClick.RemoveListener(OnOpentearmsAndConditionButton);
       marketingvalueButton.onClick.RemoveListener(OnClickMarketingInformationButton);
       
       //new 
       backButton.onClick.RemoveAllListeners();
       OnClickBack = null;
       nextButton.onClick.RemoveAllListeners();
       OnClickNext = null;
       agreeAllToggle.onValueChanged.RemoveAllListeners();
       privacyToggle.onValueChanged.RemoveAllListeners();
       termsToggle.onValueChanged.RemoveAllListeners();
       

   }

   private void OnClickBackButton()
   {
       OnClickBack?.Invoke();
   }

   private void OnClickNextButton()
   {
       OnClickNext?.Invoke();
   }

   private void CheckToggleCondition(bool isOn)
   {
       if (privacyToggle.isOn && termsToggle.isOn)
       {
           nextButton.image.sprite = yellowSprite;
           nextOutline.effectColor = orangeOutlineColor;
       }
       else
       {
           nextButton.image.sprite = graySprite;
           nextOutline.effectColor = grayOutlineColor;   
       }
   }
   
   private void FirstPageBackButton()
   {
       if (firstPage.activeInHierarchy)
       {
           CustomEvent.EmitEvent(EventEnum.ChangeState, UIEnums.Login);
       }
   }

   private void SecondPageBackButton()
   {
       secondPage.SetActive(false);
       firstPage.SetActive(true);
       nextButtonText.text = GameData.language == Language.English ? firstNextTextEng : firstNextTextKor;
       OnClickBack = FirstPageBackButton;
       OnClickNext = FirstPageNextButton;
       if (privacyToggle.isOn && termsToggle.isOn)
       {
           nextButton.image.sprite = yellowSprite;
           nextOutline.effectColor = orangeOutlineColor;
       }
   }

  

   private void FirstPageNextButton()
   {
       if (termsToggle.isOn && privacyToggle.isOn)
       {
           firstPage.SetActive(false);
           secondPage.SetActive(true);
           OnClickBack = SecondPageBackButton;
           OnClickNext = SecondPageNextButton;
           nextButton.image.sprite = graySprite;
           nextButtonText.text = GameData.language == Language.English ? secondNextTextEng : secondNextTextKor;
           nextOutline.effectColor = grayOutlineColor;
       }
       else
       {
           PopUpController.HandleError("필수 체크박스에 체크 표시를 해주세요","Please tick mark the required checkbox");
       }
   }

   private void SecondPageNextButton()
   {
       if (emailField.text == String.Empty || otpField.text == String.Empty || passwordField.text == String.Empty || confirmPasswordField.text == String.Empty)
       {
           Debug.Log("Sign up failed");

           string text1 = GameData.language == Language.English ? "Invalid email or password." : "잘못된 이메일 또는 비밀번호에요.";
           string text2 = GameData.language == Language.English ? "Please enter the correct information and try again." : "정확한 정보 입력 후, 다시 시도해주세요.";
           PopUpController.OnShowLoginPopUp(text1,text2);
          
       }
       else if (passwordField.text != confirmPasswordField.text)
       {
           // string msgKor = "잘못된 이메일 또는 비밀번호에요. 정확한 정보 입력 후, 다시 시도해주세요.";
           // string msgEng = "Incorrect email or password. After entering the correct information, please try again.";
           // PopUpController.HandleError(msgKor,msgEng);

           string text1 = GameData.language == Language.English ? "Wrong password." : "비밀번호를 잘못 입력했어요.";
           string text2 = GameData.language == Language.English ? "Please enter the correct information and try again." : "정확한 정보 입력 후, 다시 시도해주세요.";
           
           PopUpController.OnShowLoginPopUp(text1,text2);
       }
       else
       {
           PopUpController.ShowLoading(true);
           var email = emailField.text;
           var password = passwordField.text;

           var nameSplited = email.Split('@');
           
           string name = nameSplited[0];
           
           PlayerPerfHandler.Save(PlayerPerfKey.UserName,name);
          
           CallSignupApi();
       }
   }
   
   // private void Update()
   // {
   //     if (emailField.text == string.Empty || otpField.text == string.Empty || passwordField.text == string.Empty || confirmPasswordField.text == string.Empty)
   //     {
   //         submitButton.interactable = false;
   //        
   //     }
   //     else
   //     {
   //         submitButton.interactable = true;
   //     }
   //
   // }

   private void OnEmailValueChanged(string s)
   {
       if (otpField.interactable == false)
       {
           otpField.interactable = true;
       }
       CheckInputFields();
   }

   private void VerifyOtp(string otpData)
   {
       if (otpData.Length == 4)
       {
           otpInputData = otpData;
           if (otpInputData != null)
           {
               CallVerifyOtpApi();
           }
       }

       CheckInputFields();
   }

   private void CallVerifyOtpApi()
   {
       VerifyOtpData data = new VerifyOtpData(otpInputData);
       VerifyOtpApi.VerifyUser(data, VerifyOtpCallBack);
   }

   private void VerifyOtpCallBack(bool isSucces,VerifyOtpResponse response)
   {
       if (!isSucces)
       {
           CallVerifyOtpApi();
           return;
       }
       if (response.succeeded)
       {
           otpField.interactable = false;
           if (GameData.language == Language.English)
           {
               
               verificationWarningText.text = "Verified..";
           }
           else
           {
               verificationWarningText.text = "인증이 완료되었어요.";
           }
           verificationWarningText.gameObject.SetActive(true);

           string msgKor = "인증이 완료 되었어요.";
           string msgEng = "Success otp verified";
           PopUpController.HandleError(msgKor,msgEng);
           
           LogSystem.LogEvent("sucess otp verified");
       }
       else
       {
           otpField.interactable = true;
           if (GameData.language == Language.English)
           {
               verificationWarningText.text = "Not Verified.";
           }
           else
           {
                verificationWarningText.text = "확인되지 않음";
           }

           string msgKor = "잘못된 인증번호에요";
           string msgEng = "Invalid verification code";
           PopUpController.HandleError(msgKor,msgEng);

           LogSystem.LogEvent("failed otp verified {0}",response.ResponseMessage);
       }
   }


  
   
   public void OnClickSubmitButton()
   {
       if (emailField.text == String.Empty || otpField.text == String.Empty || passwordField.text == String.Empty || confirmPasswordField.text == String.Empty)
       {
           Debug.Log("Sign up failed");

           string msgKor = "잘못된 이메일 또는 비밀번호에요. 정확한 정보 입력 후, 다시 시도해주세요.";
           string msgEng = "Incorrect email or password. After entering the correct information, please try again.";
           PopUpController.HandleError(msgKor,msgEng);
          
       }
       else if (passwordField.text != confirmPasswordField.text)
       {
           string msgKor = "잘못된 이메일 또는 비밀번호에요. 정확한 정보 입력 후, 다시 시도해주세요.";
           string msgEng = "Incorrect email or password. After entering the correct information, please try again.";
           PopUpController.HandleError(msgKor,msgEng);
       }
       else
       {
           PopUpController.ShowLoading(true);
           var email = emailField.text;
           var password = passwordField.text;

           var nameSplited = email.Split('@');
           
           string name = nameSplited[0];
           
           PlayerPerfHandler.Save(PlayerPerfKey.UserName,name);
          
           CallSignupApi();
       }

       
   }

   private void CallSignupApi()
   {
       SignUpData signUpData = new SignUpData(emailField.text, passwordField.text);
       SIgnUpAPI.RegisterUser(signUpData, SignUpCallBack);
   }

   public void onClickSendOtpButton()
   {
       // var otp = otpField.text;
       // VerifyOtpData verifyOtpData = new VerifyOtpData(otp);
       // VerifyOtpApi.VerifyUser(verifyOtpData,VerifyOtpCallBack);

       if (emailField.text == string.Empty)
       {
           string msgKor = "잘못된 이메일 또는 비밀번호에요. 정확한 정보 입력 후, 다시 시도해주세요.";
           string msgEng = "Incorrect email or password. After entering the correct information, please try again.";
           PopUpController.HandleError(msgKor,msgEng);
       }
       else
       {
           SendOTPApi.SendOtp(emailField.text,OtpCallBack);
       }
   }

   private void OtpCallBack(bool isSucces,OtpResponse data)
   {
       if (!isSucces)
       {
           PopUpController.HandleError("서버 연결 문제가 발생했습니다.\n다시 시도하십시오!","We faced issue connecting to server\nPlease try again!");
           //SendOTPApi.SendOtp(emailField.text,OtpCallBack);
           return;
       }
       if (data.succeeded)
       {
           otp = data.sendOtp.otp;

           string msgKor = "OTP가 메일로 전송됩니다.";
           string msgEng = "OTP is sent to your mail";
           PopUpController.HandleError(msgKor,msgEng);

#if AutoPopulate
         //  otpField.text = otp;
#endif
         //  
           LogSystem.LogEvent("otp recived success {0}", otp);
          // sendOtp.interactable = false;
       }
       
   }

   public void SignUpCallBack(bool isSucces,RegisterResponse responseBase)
   {
       if (!isSucces)
       {
           CallSignupApi();
           return;
       }
       PopUpController.ShowLoading(false);
       
       if (responseBase.succeeded)
       {
          Debug.Log("Data : {0}"+responseBase.ResponseMessage);
           var msg = ServerMessageHandler.GetMessage(responseBase.messageCode);

         
           string msgKorean = "회원가입이 완료되었어요.";
           string msgEng = "Membership registration is complete.";
               PopUpController.HandleError(msgKorean,msgEng);
           CustomEvent.EmitEvent(EventEnum.ChangeState, UIEnums.Login);
       }
       else
       {
           var msg = ServerMessageHandler.GetMessage(responseBase.messageCode);
           string msgKorean = "올바른 정보를 입력하고 다시 시도하십시오.";
           string msgEng = "Please enter correct information and try again.";
           PopUpController.HandleError(msgKorean,msgEng);
       }
   }

   public void OnClickOnSettingButton()
   {
       CustomEvent.EmitEvent(EventEnum.ChangeState, UIEnums.Setting);
   }

   public void OnClickOnLoginButton()
   {
       CustomEvent.EmitEvent(EventEnum.ChangeState, UIEnums.Login);
   }

   private void CheckInputFields()
   {
       if (emailField.text != string.Empty  && otpField.text != string.Empty && passwordField.text != string.Empty &&
           confirmPasswordField.text != string.Empty)
       {
           nextButton.image.sprite = yellowSprite;
           nextButtonText.text = GameData.language == Language.English ? secondNextTextEng : secondNextTextKor;
           nextOutline.effectColor = orangeOutlineColor;
       }
       else
       {
           nextButton.image.sprite = graySprite;
           nextButtonText.text = GameData.language == Language.English ? secondNextTextEng : secondNextTextKor;
           nextOutline.effectColor = grayOutlineColor;
       }
   }


   public void OnOpenPersonalInformationButton()
   {
       PopUpController.ShowPersonalInformation();
   }

   public void OnOpentearmsAndConditionButton()
   {
       PopUpController.ShowTearmsAndConditionBlock();
   }

   public void OnClickMarketingInformationButton()
   {
       PopUpController.ShowMarketingInformation();
   }

   public void ClosePersonalInformationButton()
   {
       PopUpController.ClosePersonalInformation();
   }
   
   public void CloseTearmsAndConditionInformationButton()
   {
       PopUpController.CloseTearmsAndConditionBlock();
   }
   
   public void CloseMarketingInformationButton()
   {
       PopUpController.CloseMarketingInformation();
   }
   
   


}
