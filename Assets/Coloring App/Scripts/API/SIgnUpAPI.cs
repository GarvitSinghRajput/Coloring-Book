using System;
using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;
using RestAPI;
using UnityEngine;

public class SIgnUpAPI : ApiBase
{
    private static string RegisterURL = ServiceURL.BaseURL + "user/register";

    public delegate void RegisterCallBack(bool succesful,RegisterResponse responseBase);
    
    public static void RegisterUser(SignUpData signUpData, RegisterCallBack registerCallBack)
    {
        var sendingdata = JsonConvert.SerializeObject(signUpData);
        WebRequest(RegisterURL,sendingdata, ((url, success, aData) => HandleRegistration(success,aData,registerCallBack)));
    }

    private static void HandleRegistration(bool aSuccess, object aData, RegisterCallBack callBack)
    {
        Debug.Log("data {0}"+aData.ToString());
        if (aSuccess)
        {
            var registerResponse = JsonConvert.DeserializeObject<RegisterResponse>(aData.ToString());
            callBack?.Invoke(aSuccess,registerResponse);
        }
        else
        {
            callBack?.Invoke(aSuccess,null);
        }
    }
}

[Serializable]
public class RegisterResponse : ResponseBase
{
    public int messageCode;
    // public SendOtp sendOtp;
}