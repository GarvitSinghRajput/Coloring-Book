using System.Collections;
using System.Collections.Generic;
using RestAPI;
using Newtonsoft.Json;
using UnityEngine;

public class BookPageApi : ApiBase
{
    private const string BaseBookPageApi = ServiceUrl.RealBaseUrl + "book_pages/";
    private const string AddUrl = BaseBookPageApi + "add";
    private const string GetUrl = BaseBookPageApi + "get";
    private const string UpdateUrl = BaseBookPageApi + "update";

    #region PageAdd
    
    public delegate void BookPageAddCallback(bool sucess,BookPageAddResponse addResponse);

    public static void BookPageAdd(BookPageAddData addData, BookPageAddCallback addCallback)
    {
        var jsonData = JsonConvert.SerializeObject(addData);
        Debug.Log($"BookPageAdd Data : {jsonData}");
        WebRequest(AddUrl,jsonData,(url, success, data) => HandleBookPageAdd(success,data,addCallback));
    }

    private static void HandleBookPageAdd(bool aSuccess, object aData,BookPageAddCallback callback)
    {
        if (aSuccess)
        {
            var responseData = JsonConvert.DeserializeObject<BookPageAddResponse>(aData.ToString());
            callback?.Invoke(aSuccess,responseData);
            Debug.Log("BookPageAddHandleResponse \n"+aData.ToString());
        }
        else
        {
            callback?.Invoke(aSuccess,null);
        }
    }
    

    #endregion

    #region PageGet

    public delegate void BookPageGetCallback(bool succesful,BookPageGetResponse getResponse);

    public static void BookPageGet(BookPageGetData getData, BookPageGetCallback getCallback)
    {
        var jsonData = JsonConvert.SerializeObject(getData);
        WebRequest(GetUrl,jsonData,(url, success, data) => HandleBookPageGet(success,data,getCallback));
    }

    private static void HandleBookPageGet(bool aSuccess, object aData,BookPageGetCallback callback)
    {
        if (aSuccess)
        {
            var responseData = JsonConvert.DeserializeObject<BookPageGetResponse>(aData.ToString());
            callback?.Invoke(aSuccess,responseData);
            Debug.Log("BookPageGetHandleResponse \n" + aData.ToString());
        }
        else
        {
            callback?.Invoke(aSuccess,null);
        }
    }
    
    #endregion

    #region PageUpdate

    public delegate void BookPageUpdateCallback(bool succesful,BookPageUpdateResponse updateResponse);

    public static void BookPageUpdate(BookPageUpdateData updateData, BookPageUpdateCallback updateCallback)
    {
        var jsonData = JsonConvert.SerializeObject(updateData);
        Debug.Log("BookpageUpdate data : "+jsonData);
        WebRequest(UpdateUrl,jsonData,(url, success, data) => HandleBookPageUpdate(success,data,updateCallback));
    }

    private static void HandleBookPageUpdate(bool aSuccess, object aData,BookPageUpdateCallback callback)
    {
        if (aSuccess)
        {
            var responseData = JsonConvert.DeserializeObject<BookPageUpdateResponse>(aData.ToString());
            callback?.Invoke(aSuccess,responseData);
            Debug.Log("BookPageUpdateHandleResponse \n"+aData.ToString());
        }
        else
        {
            callback?.Invoke(aSuccess,null);
        }
    }
    

    #endregion
    
}
