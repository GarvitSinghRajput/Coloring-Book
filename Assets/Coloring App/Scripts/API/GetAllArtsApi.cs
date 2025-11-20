using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;
using RestAPI;
using UnityEngine;



public class ArtFilterSend
{
    public string age;
    public string self;
    public string likes;
}


public class GetAllArtsApi : ApiBase
{
    private static string GetAllArt = ServiceURL.BaseURL + "boostup/get_all_arts";
    public delegate void GetAllArtCallBack(bool success, GetAllArtResponse getAllArtResponse);
    public delegate void PicDownloadCallBack(bool successful,Sprite image);
    
    public static void GetAllArts(GetAllArtCallBack callBack)
    {
        WebRequestGet(GetAllArt, ((url, success, aData) => HandleGetAllArt(success,aData,callBack)));
    }
    
    public static void DownloadPic(string ImageURl, PicDownloadCallBack callBack = null)
    {
       // Debug.LogFormat("Url {0}", ServiceURL.BaseURL + ImageURl);
        WebRequestGetImage(ServiceURL.BaseURL + ImageURl, ((url, success, aData) => HandlePicDownload(success, aData, callBack)));
    }

    private static void HandlePicDownload(bool aSuccess, object aData, PicDownloadCallBack callBack)
    {
        if (aSuccess)
        {
            var tex = (Texture2D) aData;
            tex.Compress(false);
           
            var img = Sprite.Create(tex, new Rect(0.0f, 0.0f, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100.0f);
            callBack?.Invoke(aSuccess,img);
        }
        else
        {
            callBack?.Invoke(aSuccess,null);
        }

    }


    private static void HandleGetAllArt(bool aSuccess, object data, GetAllArtCallBack callBack)
    {
        
        Debug.Log((data.ToString()));
        if (aSuccess)
        {
            GetAllArtResponse response = JsonConvert.DeserializeObject<GetAllArtResponse>(data.ToString());
            callBack?.Invoke(aSuccess,response);
        }
        else
        {
            callBack?.Invoke(aSuccess,null);
            Debug.Log("ydgsfdhj" + aSuccess);
        }
    }
}