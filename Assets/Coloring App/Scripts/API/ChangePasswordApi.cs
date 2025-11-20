using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;
using RestAPI;
using UnityEngine;

public class ChangePasswordApi : ApiBase
{
    private static string ChangePassword = ServiceURL.BaseURL + "user/password_change";
    public delegate void ChangePasswordCallBack(bool isSucces,ResponseBase data);

    public static void PasswordChange(ChangePasswordData changePasswordData ,ChangePasswordCallBack callBack)
    {
        var sendingdata = JsonConvert.SerializeObject(changePasswordData);
        Debug.Log(sendingdata);
        WebRequest(ChangePassword,sendingdata, ((url, success, aData) => HandleChangePassword(success,aData,callBack)));
    }

    private static void HandleChangePassword(bool aSuccess, object data, ChangePasswordCallBack callBack)
    {
        Debug.Log("data" + data.ToString());
        if (aSuccess)
        {
            ResponseBase response = JsonConvert.DeserializeObject<ResponseBase>(data.ToString());
            callBack?.Invoke(aSuccess,response);
        }
        else
        {
            callBack?.Invoke(aSuccess,null);
        }
    }
}