using System;
using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;
using RestAPI;
using UnityEngine;

public class GetStickerAPI : ApiBase
{
    private const string GetStickerURL = ServiceURL.BaseURL + "sticker/get";

    public delegate void GetStickerCallBack(bool succeeded,StickerResponse result);
    
    public static void GetStickerData(StickerGetData stickerGetData, GetStickerCallBack getStickerCallBack)
    {
        var sendingdata = JsonConvert.SerializeObject(stickerGetData);
        WebRequest(GetStickerURL,sendingdata, ((url, success, aData) => HandleStickerData(success,aData,getStickerCallBack)));
    }

    private static void HandleStickerData(bool aSuccess, object aData, GetStickerCallBack getStickerCallBack)
    {
        Debug.Log("data {0}"+aData.ToString());
        if (aSuccess)
        {
            var result = JsonConvert.DeserializeObject<StickerResponse>(aData.ToString());
            getStickerCallBack?.Invoke(aSuccess,result);
        }
        else
        {
            getStickerCallBack?.Invoke(aSuccess,null);
        }
    }
}

namespace Stickers
{
    [Serializable]
    public class List
    {
        public string _id;
        public string user_id;
        public string name;
        public string category;
        public string drawingObj;
        public string base64Image;
        public DateTime created_at;
        public DateTime updated_at;
        public int __v;
        public Texture2D Texture2D;
        public Sprite GetSprite()
        {
            Texture2D tex = new Texture2D(2, 2);
            byte[] bytes = Convert.FromBase64String(base64Image);
            tex.LoadImage(bytes);
            Texture2D = tex;
            Sprite sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f),
                500.0f);
            return sprite;
        }
    }
}


public class StickerResponse : ResponseBase
{
    public Result result;
}


public class Result
{
    public int count;
    public List<Stickers.List> list;
}