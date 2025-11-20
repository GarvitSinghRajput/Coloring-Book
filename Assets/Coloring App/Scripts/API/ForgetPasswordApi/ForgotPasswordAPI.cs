using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;
using RestAPI;
using UnityEngine;

public class ForgotPasswordAPI : ApiBase
{
    private const string ForgetPasswordURL = ServiceURL.BaseURL + "user/forget_password";
    private const string ForgetPasswordSetURL = ServiceURL.BaseURL + "user/forget_pwd_change";
    public delegate void ForgetPasswordCallBack(bool succesful,ForgetPasswordResponse data);
    public delegate void ForgetPasswordSetCallBack(bool succesful,ForgetPasswordSetResponse data);

    #region FindForgetPassword
    
    public static void ForgetPassword(ForgetPasswordData data, ForgetPasswordCallBack forgetPasswordCallBack)
    {
        var jsonData = JsonConvert.SerializeObject(data);
        WebRequest(ForgetPasswordURL,jsonData,((url, success, aData) => HandleForgetPasswordCallback(success,aData,forgetPasswordCallBack)));
    }

    private static void HandleForgetPasswordCallback(bool aSucces, object aData, ForgetPasswordCallBack callBack)
    {
        if (aSucces)
        {
            var response = JsonConvert.DeserializeObject<ForgetPasswordResponse>(aData.ToString());
            callBack?.Invoke(aSucces,response);
        }
        else
        {
            callBack?.Invoke(aSucces,null);
        }
    }
    #endregion

    #region SetPassword
    public static void SetForgetPassword(ForgetPasswordSetData data, ForgetPasswordSetCallBack forgetPasswordCallBack)
    {
        var jsonData = JsonConvert.SerializeObject(data);
        WebRequest(ForgetPasswordSetURL,jsonData,((url, success, aData) => HandleSetForgetPasswordCallback(success,aData,forgetPasswordCallBack)));
    }

    private static void HandleSetForgetPasswordCallback(bool aSucces, object aData, ForgetPasswordSetCallBack callBack)
    {
        if (aSucces)
        {
            var response = JsonConvert.DeserializeObject<ForgetPasswordSetResponse>(aData.ToString());
            callBack?.Invoke(aSucces,response);
        }
        else
        {
            callBack?.Invoke(aSucces,null);
        }
    }

    #endregion
}
