using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;
using RestAPI;
using UnityEngine;

public class StickerPdfApi : ApiBase
{
   private const string stickerApiUrl = ServiceUrl.RealBaseUrl + "drawing_json/create_shared_pdf";

   public delegate void StickerPdfCallback(bool succesful, StickerPdfResponse response);

   public static void CallStickerApi(StickerPdfData _data, StickerPdfCallback callback)
   {
      var jsonData = JsonConvert.SerializeObject(_data);
      WebRequest(stickerApiUrl,jsonData,((url, success, data) => HandleStickerApi(success,data,callback)));
   }

   private static void HandleStickerApi(bool isSuccessful, object _data, StickerPdfCallback _callback)
   {
      if (isSuccessful)
      {
         var response = JsonConvert.DeserializeObject<StickerPdfResponse>(_data.ToString());
         _callback?.Invoke(isSuccessful,response);
      }
      else
      {
         _callback?.Invoke(isSuccessful,null);
      }
   }
   
}
