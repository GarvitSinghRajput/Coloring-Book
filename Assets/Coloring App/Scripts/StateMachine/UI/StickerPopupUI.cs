using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;
using CustomEvent = Event.CustomEvent;

public class StickerPopupUI : MonoBehaviour
{
    [SerializeField] private GameObject detailFormGo, verifyOtpGo;
    
    [Header("FILL DETAIL Form")]
    [SerializeField] private TMP_InputField nameInputField;
    [SerializeField] private TMP_InputField mobileNumberInputField,
                                        postalCodeInputField,
                                        address1InputField,
                                        address2InputField;

    [SerializeField] private Button findAddressButton,
                                    confirmButton,
                                    closePopupButton;

    [Header("Verify OTP form")] 
    
    [SerializeField] private TMP_InputField verifyOtpInputField;
    [SerializeField] private Button confirmVerifyButton;
    
    private string tempOTPHodler;
    private string tempMobileNumberHolder;
    private string userName;
    private string userAddress;
    private string pincode;
    


    private void OnEnable()
    {
        findAddressButton.onClick.AddListener(OnClick_FindAddress);
        confirmButton.onClick.AddListener(OnClick_ConfirmButton);
        closePopupButton.onClick.AddListener(OnClick_ClosePopup);
        confirmVerifyButton.onClick.AddListener(OnClick_ConfirmOtpVerify);
        detailFormGo.SetActive(true);
        verifyOtpGo.SetActive(false);
    }

    private void OnDisable()
    {
        findAddressButton.onClick.RemoveAllListeners();
        confirmButton.onClick.RemoveAllListeners();
        closePopupButton.onClick.RemoveAllListeners();
        confirmVerifyButton.onClick.RemoveAllListeners();
        ResetFields();
    }

    private void ResetFields()
    {
        nameInputField.text = string.Empty;
        mobileNumberInputField.text = string.Empty;
        postalCodeInputField.text = string.Empty;
        address1InputField.text = string.Empty;
        address2InputField.text = string.Empty;
        verifyOtpInputField.text = string.Empty;


        tempOTPHodler = string.Empty;
        tempMobileNumberHolder = string.Empty;
        userName = string.Empty;
        userAddress = string.Empty;
        pincode = string.Empty;
    }

    private void OnClick_ConfirmButton()
    {
        PopUpController.ShowLoading(true);
        StickerSendOtpData otpData = new StickerSendOtpData(mobileNumberInputField.text);
        StickerAPI.StickerSendOTP(otpData,StickerSendOtpCallback);
    }

    private void StickerSendOtpCallback(bool isSuccess,StickerSendOtpResponse response)
    {
        if (!isSuccess)
        {
            OnClick_ConfirmButton();
            return;
        }
        Debug.Log($"Response mes {response.succeeded} || Response code {response.ResponseCode} || OTP : {response.sendOtp.otp} || Msg {response.ResponseMessage}");
        
        if (response.succeeded)
        {
            tempOTPHodler = response.sendOtp.otp;
            tempMobileNumberHolder = mobileNumberInputField.text;
            userName = nameInputField.text;
            userAddress = $"{address1InputField.text} {address2InputField.text}";
            pincode = postalCodeInputField.text;
            
            //verifyOtpInputField.text = tempOTPHodler;
            //detailFormGo.SetActive(false);
            //verifyOtpGo.SetActive(true);
            OnClick_ConfirmOtpVerify();
        }
        
    }

    private void OnClick_FindAddress()
    {
        
    }
    
    private void OnClick_ClosePopup()
    {
       gameObject.SetActive(false);
    }

    private void OnClick_ConfirmOtpVerify()
    {
        //CALL VERIFY API

        // if (string.IsNullOrEmpty(verifyOtpInputField.text) || string.IsNullOrWhiteSpace(verifyOtpInputField.text))
        // {
        //     PopUpController.HandleError("OTP 입력");
        //     return;
        // }
        StickerVerifyOtpData verifyOtpData = new StickerVerifyOtpData(tempMobileNumberHolder, tempOTPHodler);
        StickerAPI.StickerVerifyOtp(verifyOtpData,StickerVerifyOtpCallback);
    }

    private void StickerVerifyOtpCallback(bool isSucces,StickerVerifyOtpResponse response)
    {
        if (!isSucces)
        {
            OnClick_ConfirmOtpVerify();
            return;
        }
        if (response.succeeded && response.varifyOtp)
        {
            Debug.Log("verifyOTP Worked");
            CallStickerPrintRequest();
        }
    }

    private void CallStickerPrintRequest()
    {
        Debug.Log("CALLING PRINTREQUEST API");
        StickerPrintRequestData printRequestData = new StickerPrintRequestData("ColouringGame", userName, tempMobileNumberHolder, userAddress,pincode);
        StickerAPI.StickerPrintRequest(printRequestData,StickerPrintRequestCallback);
    }

    private void StickerPrintRequestCallback(bool isSucces,StickerPrintRequestResponse response)
    {
        if (!isSucces)
        {
            CallStickerPrintRequest();
            return;
        }
        Debug.Log($"PrintRequestResponse\n responseMessage : {response.ResponseMessage}\n response Result : {response.result}");
        if (response.succeeded)
        {
            PopUpController.ShowLoading(false);
            Debug.Log($"PrintRequestResponse\n responseMessage : {response.ResponseMessage}\n response Result : {response.result}");
            this.gameObject.SetActive(false);
            CustomEvent.EmitEvent(EventEnum.ChangeState, UIEnums.MainMenu);
            PopUpController.OnBookPopUpOpen();
        }
    }
}
