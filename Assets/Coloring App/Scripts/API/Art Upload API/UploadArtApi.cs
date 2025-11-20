using System;
using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;
using RestAPI;
using UnityEngine;

public class UploadArtApi : ApiBase
{
    private static string UploadArt = ServiceURL.BaseURL + "boostup/upload_art";
    public delegate void UploadArtUICallBack(bool apiSuccesful, UpdateArtResponse updateArtResponse);

    public static void UploadArtUI(byte[] image, string artKey, UploadArtUICallBack callBack)
    {
        WWWForm formData = new WWWForm();
        formData.AddBinaryData("art", image);
        formData.AddField("art_key",artKey);
        
        WebRequest(UploadArt,formData,  ((url, success, aData) => HandleUploadArt(success,aData,callBack)));
    }

    private static void HandleUploadArt(bool aSuccess, object data, UploadArtUICallBack callBack)
    {
        
        Debug.Log((data.ToString()));
        if (aSuccess)
        {
            UpdateArtResponse response = JsonConvert.DeserializeObject<UpdateArtResponse>(data.ToString());
            callBack?.Invoke(aSuccess,response);
        }
        
        else
        {
            Debug.Log("ydgsfdhj" + aSuccess);
            callBack?.Invoke(aSuccess,null);
        }
    }
}