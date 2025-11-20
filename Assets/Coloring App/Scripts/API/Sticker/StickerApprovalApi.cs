using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;
using RestAPI;
using UnityEngine;

public class StickerApprovalApi : ApiBase
{
    public const string StickerApprovalUrl = ServiceUrl.RealBaseUrl + "sticker/approval_response";

    public delegate void StickerApprovalCallback(bool isSucces,StickerApprovalResponse _resultResponse);

    public static void StickerApproval(StickerApprovalCallback _callback)
    {
       WebRequestGet(StickerApprovalUrl,(url, success, data) => HandleStickerApproval(success,data,_callback));
    }

    private static void HandleStickerApproval(bool aSucces, object aData, StickerApprovalCallback _approvalCallback)
    {
        if (aSucces)
        {
            Debug.Log($"StickerApprovalResponse => \n{aData.ToString()}");
            var response = JsonConvert.DeserializeObject<StickerApprovalResponse>(aData.ToString());
            _approvalCallback?.Invoke(aSucces,response);
        }
        else
        {
            _approvalCallback?.Invoke(aSucces,null);
        }
    }
}

public class StickerApprovalResponse : ResponseBase
{
    public StickerApproval.Result result;
}

namespace StickerApproval
{

    public class Result
    {
        public bool status { get; set; }
        public string requestApproval { get; set; }
    }
}
