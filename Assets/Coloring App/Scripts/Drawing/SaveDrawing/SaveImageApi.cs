using Drawing.SaveDrawing;
using Newtonsoft.Json;
using RestAPI;
using UnityEngine;

namespace Drawing.SaveDrawing
{
}
    
    
    public class SaveImageApi : ApiBase
    {
        private static string SaveImage = ServiceURL.BaseURL + "drawing_json/add";
        public delegate void SaveDrawing(bool succes, ResponseBase updateArtResponse);

        public static void UploadArtUI(UploadImageSend uploadImageSend, SaveDrawing callBack)
        {
            string json = JsonConvert.SerializeObject(uploadImageSend);
            
            Debug.LogFormat("Json {0}", json);
            
            WebRequest(SaveImage, json, ((url, success, data) => HandleUploadArt(success, data, callBack)  ));
            
            // WebRequest(UploadArt,formData,  ((url, success, aData) => HandleUploadArt(success,aData,callBack)));
        }

        private static void HandleUploadArt(bool aSuccess, object data, SaveDrawing callBack)
        {
        
            Debug.Log((data.ToString()));
            if (aSuccess)
            {
                ResponseBase response = JsonConvert.DeserializeObject<ResponseBase>(data.ToString());
                callBack?.Invoke(aSuccess,response);
            }
        
            else
            {
                callBack?.Invoke(aSuccess,null);
                Debug.Log("ydgsfdhj" + aSuccess);
            }
        }
    }
