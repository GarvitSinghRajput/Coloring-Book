using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;
using RestAPI;
using UnityEngine;

public class AddUserDetailAPI : ApiBase
{
    private static string UserDetail = ServiceURL.BaseURL + "boostup/add_usr_details";
    public delegate void UserDetailCallBack(bool succesful,AddUserResponse data);

    public static void AddUserDetail(UserDetailData userDetailData ,UserDetailCallBack callBack)
    {
        var sendingdata = JsonConvert.SerializeObject(userDetailData);
        Debug.Log(sendingdata);
        WebRequest(UserDetail,sendingdata, ((url, success, aData) => HandleAddUserDetail(success,aData,callBack)));
        
    }

    private static void HandleAddUserDetail(bool aSuccess, object data, UserDetailCallBack callBack)
    {
        if (aSuccess)
        {
            AddUserResponse response = JsonConvert.DeserializeObject<AddUserResponse>(data.ToString());
            callBack?.Invoke(aSuccess,response);
        }
        else
        {
            callBack?.Invoke(aSuccess,null);
        }
    }
}