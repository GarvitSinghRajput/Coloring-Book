using Newtonsoft.Json;
using RestAPI;
using UnityEngine;

namespace Drawing.SaveDrawing
{

    public class DownloadPdfResponse : ResponseBase
    {
        public string PDFgenerate;
    }
    public class DownloadPdf : ApiBase
    {
        private static string SaveImage = ServiceURL.BaseURL + "boostup/generate_pdf";
        public delegate void SaveDrawing( bool asucess,  DownloadPdfResponse updateArtResponse);

        public static void GeneratePdfUrl(PdfDownloadSend pdfDownloadSend, SaveDrawing callBack)
        {
            string json = JsonConvert.SerializeObject(pdfDownloadSend);
            
            Debug.LogFormat("Json {0}", json);
            
            WebRequest(SaveImage, json, ((url, success, data) => HandleUploadArt(success, data, callBack)  ));
            
            // WebRequest(UploadArt,formData,  ((url, success, aData) => HandleUploadArt(success,aData,callBack)));
        }

        private static void HandleUploadArt(bool aSuccess, object data, SaveDrawing callBack)
        {
        
            Debug.Log((data.ToString()));
            if (aSuccess)
            {
                DownloadPdfResponse response = JsonConvert.DeserializeObject<DownloadPdfResponse>(data.ToString());
                response.PDFgenerate = ServiceURL.BaseURL + response.PDFgenerate;

                if (response.succeeded)
                {
                    callBack?.Invoke( true, response);
                }
                else
                {
                    callBack?.Invoke( false, response);
                }
                
               
            }
        
            else
            {
                callBack?.Invoke( false, null);
                Debug.Log("ydgsfdhj" + aSuccess);
            }
        }
    }
}