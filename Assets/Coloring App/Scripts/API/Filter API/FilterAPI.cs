using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;
using RestAPI;
using UnityEngine;
  
  
public class FilterAPI : ApiBase
{
    private static string FilterArt = ServiceURL.BaseURL + "boostup/art_filter";
    public  delegate void FilterCallBack(bool isSuccess,GetAllArtResponse data);
  
    public static void ArtFilter(FilterArtData filterData ,FilterCallBack callBack)
    {
        var sendingdata = JsonConvert.SerializeObject(filterData);
        Debug.Log(sendingdata);
        WebRequest(FilterArt,sendingdata, ((url, success, aData) => HandleFilterArt(success,aData,callBack)));
    }
 
    private static void HandleFilterArt(bool aSuccess, object data, FilterCallBack callBack)
    {
        Debug.Log("data" + data.ToString());
        if (aSuccess)
        {
            GetAllArtResponse response = JsonConvert.DeserializeObject<GetAllArtResponse>(data.ToString());
            callBack?.Invoke(aSuccess,response);
        }
        else
        {
            callBack?.Invoke(aSuccess,null);
        }
    }
}