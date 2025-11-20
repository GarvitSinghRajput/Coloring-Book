using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using RestAPI;
using Newtonsoft.Json;

public  class UpdateStickerApi : ApiBase
{
    private const string UpdateDrawingURL = ServiceUrl.RealBaseUrl + "drawing_json/update";
    public delegate void UpdateStickerCallback(bool isSucces,UpdateStickerResponse _stickerResponse);

    public static void UpdateSticker(UpdateStickerData updateData, UpdateStickerCallback _updateStickerCallback)
    {
        var jsonData = JsonConvert.SerializeObject(updateData);
        Debug.Log("UpdateSticker : "+jsonData);
        WebRequest(UpdateDrawingURL,jsonData,((url, success, data) =>HandleUpdateSticker(success,data,_updateStickerCallback) ));
    }

    private static void HandleUpdateSticker(bool aSucces, object aData, UpdateStickerCallback _updateCallback)
    { 
        Debug.Log("UpdateSticker response : "+aData.ToString());
        if (aSucces)
        {
            var response = JsonConvert.DeserializeObject<UpdateStickerResponse>(aData.ToString());
            _updateCallback?.Invoke(aSucces,response);
           
        }
        else
        {
            _updateCallback?.Invoke(aSucces,null);
        }
    }
    
}


public class UpdateStickerData
{
    public string drawing_id;
    public string drawingObj;
    public string base64Image;

    public UpdateStickerData(string id, string drawingObject, string base64)
    {
        drawing_id = id;
        drawingObj = drawingObject;

        base64Image = base64;
    }
}

public class UpdateStickerResponse : ResponseBase
{
    public string drawingObj;
}