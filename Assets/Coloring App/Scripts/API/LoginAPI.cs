using System.Collections;
using System.Collections.Generic;
using RestAPI;
using UnityEngine;
using Newtonsoft.Json;

public class LoginAPI : ApiBase 
{
    private static string LoginURL = ServiceURL.BaseURL + "user/login";
    public delegate void LoginCallBack(bool succesful,LoginResponse data);

    public static void LoginUser(LoginData loginData,LoginCallBack callBack)
    {
        var sendingdata = JsonConvert.SerializeObject(loginData);
        Debug.Log(sendingdata);
        WebRequest(LoginURL,sendingdata, ((url, success, aData) => HandleLogin(success,aData,callBack)));
        
    }

    private static void HandleLogin(bool aSuccess, object data, LoginCallBack callBack)
    {
        Debug.Log(data.ToString());
        if (aSuccess)
        {
            LoginResponse response = JsonConvert.DeserializeObject<LoginResponse>(data.ToString());
            ApiBase.SetAuthToken(response.loginUser);
            callBack?.Invoke(aSuccess,response);
        }
        else
        {
            callBack?.Invoke(aSuccess,null);
        }
    }
}
