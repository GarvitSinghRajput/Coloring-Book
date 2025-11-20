using System;
using System.Collections;
using System.Collections.Generic;
using RestAPI;
using UnityEngine;
using Newtonsoft.Json;

public class DeleteAccountAPi : ApiBase
{
    private const string DeleteAccountUrl = ServiceUrl.BaseURL + "delete_account";

    public delegate void DeleteAccountCallback(bool successful, DeleteAccountResponse response);

    public static void DeleteAccount(DeleteAccountData data,DeleteAccountCallback _callback)
    {
        var jsonData = JsonConvert.SerializeObject(data);
        Debug.Log("Delete Account data : " + jsonData);
        WebRequest(DeleteAccountUrl,jsonData,((url, success, data) => HandleDeleteAccount(success,data ,_callback)));
    }

    private static void HandleDeleteAccount(bool aSuccess, object aData, DeleteAccountCallback callback)
    {

        Debug.Log("DeleteAccountResponse : "+aData);
        if (aSuccess)
        {
            var response = JsonConvert.DeserializeObject<DeleteAccountResponse>(aData.ToString());
            callback?.Invoke(aSuccess,response);
        }
        else
        {
            callback?.Invoke(aSuccess,null);
        }
    }
    
    
    
}

public class DeleteAccountData
{
    public string reason;
    public string password;

    public DeleteAccountData(string reason, string password)
    {
        this.reason = reason;
        this.password = password;
    }
}

public class DeleteAccountResponse : ResponseBase
{
    public DeleteAcc deleteAcc;
}

public class DeleteAcc
{
    public bool acknowledged;
    public int deletedCount;
}
