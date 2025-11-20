using System;
using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;
using RestAPI;
using UnityEngine;

public class ArtLikeApi : ApiBase
{
    private static string ArtLike = ServiceURL.BaseURL + "boostup/art_like";
    public delegate void ArtLikeCallBack(bool successful,ArtLikeResponse data);

    public static void LikeImage(ArtLikeData artLikeData ,ArtLikeCallBack callBack)
    {
        var sendingdata = JsonConvert.SerializeObject(artLikeData);
        Debug.Log(sendingdata);
       // WebRequest(ArtLike,sendingdata, ((url, success, aData) => HandleArtLike(success,aData,callBack)));
        WebRequest(ArtLike,sendingdata, ((url, success, aData) => HandleArtLike(success,aData,callBack)));
    }

    private static void HandleArtLike(bool aSuccess, object data, ArtLikeCallBack callBack)
    {
        Debug.Log("data" + data.ToString());
        if (aSuccess)
        {
            ArtLikeResponse response = JsonConvert.DeserializeObject<ArtLikeResponse>(data.ToString());
            callBack?.Invoke(aSuccess,response);
        }
        else
        {
            callBack?.Invoke(aSuccess,null);
        }
    }
}
