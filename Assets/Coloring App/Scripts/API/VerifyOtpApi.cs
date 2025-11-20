using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;
using RestAPI;
using UnityEngine;

public class VerifyOtpApi : ApiBase
{
    private const string VerifyOtpURL = ServiceURL.BaseURL + "user/verify_otp";
    public delegate void VerifyOtpCallBack(bool succesful,VerifyOtpResponse data);

    public static void VerifyUser(VerifyOtpData verifyOtpData,VerifyOtpCallBack callBack)
    {
        var sendingdata = JsonConvert.SerializeObject(verifyOtpData);
        Debug.Log(sendingdata);
        WebRequest(VerifyOtpURL,sendingdata, ((url, success, aData) => HandleVerifyOtp(success,aData,callBack)));
        
    }

    private static void HandleVerifyOtp(bool aSuccess, object aData, VerifyOtpCallBack callBack)
    {
        Debug.Log("otpcallback "+aData.ToString());
        if (aSuccess)
        {
            VerifyOtpResponse response = JsonConvert.DeserializeObject<VerifyOtpResponse>(aData.ToString());
            callBack?.Invoke(aSuccess,response);
            
        }
        else
        {
            callBack?.Invoke(aSuccess,null);
        }
    }
}