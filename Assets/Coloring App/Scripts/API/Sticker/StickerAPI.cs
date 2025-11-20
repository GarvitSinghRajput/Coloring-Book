using System.Collections;
using System.Collections.Generic;
using RestAPI;
using Newtonsoft.Json;
using UnityEngine;

public class StickerAPI : ApiBase
{
    private static string BaseStickerURL = ServiceUrl.RealBaseUrl + "sticker/";
    private static string SendMobileOtpUrl = BaseStickerURL + "send_mobile_otp";
    private static string VerifyMobileOtpUrl = BaseStickerURL + "verify_mobile_otp";
    private static string PrintRequestUrl = BaseStickerURL + "printRequest";

    #region SendMobileOtp

    public delegate void StickerSendOtpCallback(bool succesful,StickerSendOtpResponse responseData);

    public static void StickerSendOTP(StickerSendOtpData sendOtpData, StickerSendOtpCallback callback)
    {
        var sendingData = JsonConvert.SerializeObject(sendOtpData);
        Debug.Log(("StickerSendOtpData : "+sendingData));
        WebRequest(SendMobileOtpUrl,sendingData,((url, success, data) => HandleStickerSendOtp(success,data,callback) ));
    }

    private static void HandleStickerSendOtp(bool aSuccess, object adata, StickerSendOtpCallback acallback)
    {
        if (aSuccess)
        {
            StickerSendOtpResponse response = JsonConvert.DeserializeObject<StickerSendOtpResponse>(adata.ToString());
            acallback?.Invoke(aSuccess,response);
            Debug.Log("Data Received in Sticker SendOTP => \n"+adata.ToString());
        }
        else
        {
            acallback?.Invoke(aSuccess,null);
        }
    }

    #endregion

    #region VerifyMobileOTP

    public delegate void StickerVerifyOtpCallback(bool isSuccess,StickerVerifyOtpResponse responseData);

    public static void StickerVerifyOtp(StickerVerifyOtpData verifyOtpdata, StickerVerifyOtpCallback callback)
    {
        var jsonData = JsonConvert.SerializeObject(verifyOtpdata);
        //Debug.Log("SENDING DATA : "+Data);
        WebRequest(VerifyMobileOtpUrl,jsonData,((url, success, data) => HandleStickerVerifyOtp(success,data,callback)));
    }

    public static void HandleStickerVerifyOtp(bool aSuccess, object aData, StickerVerifyOtpCallback aCallback)
    {
        if (aSuccess)
        {
            StickerVerifyOtpResponse response = JsonConvert.DeserializeObject<StickerVerifyOtpResponse>(aData.ToString());
            Debug.Log("StickerVerifyData :\n"+aData.ToString());    
            aCallback?.Invoke(aSuccess,response);
        }
        else
        {
            aCallback?.Invoke(aSuccess, null);
        }
        
    }



    #endregion

    #region PrintRequest

    public delegate void PrintRequestCallback(bool succesful,StickerPrintRequestResponse _response);

    public static void StickerPrintRequest(StickerPrintRequestData printRequestData, PrintRequestCallback callback)
    {
        var jsonData = JsonConvert.SerializeObject(printRequestData);
        Debug.Log("printRequestJson : " + jsonData);
        WebRequest(PrintRequestUrl,jsonData,((url, success, data) => HandlePrintRequest(success,data,callback)));
    }

    public static void HandlePrintRequest(bool aSuccess, object aData, PrintRequestCallback callback)
    { 
        Debug.Log("Sticker Print Request Data0: \n"+aData.ToString());
        if (aSuccess)
        {
            Debug.Log("Sticker Print Request Data: \n"+aData.ToString());
            var response = JsonConvert.DeserializeObject<StickerPrintRequestResponse>(aData.ToString());
            callback?.Invoke(aSuccess,response);
        }
        else
        {
            callback?.Invoke(aSuccess,null);
        }
    }

    #endregion

}
