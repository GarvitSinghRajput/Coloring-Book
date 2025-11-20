using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;
using RestAPI;
using UnityEngine;

public class GetVideoAPI : ApiBase
{
    private static string GetVideoURL = ServiceURL.BaseURL + "video_chapter/get";
    public delegate void GetVideoCallBack(bool succesful, VideoPlayerResponse data);

    public static void PlayVideo(GetVideoCallBack callBack)
    {
        LogSystem.LogEvent("VideoUrl {0}", GetVideoURL);
        WebRequestGet(GetVideoURL, ((url, success, aData) => HandelVideoPlayer(success,aData,callBack)));
    }

    private static void HandelVideoPlayer(bool aSuccess, object data, GetVideoCallBack callBack)
    {
        Debug.Log(data.ToString());
        if (aSuccess)
        {
            VideoPlayerResponse response = JsonConvert.DeserializeObject<VideoPlayerResponse>(data.ToString());
            callBack?.Invoke(aSuccess,response);
        }
        else
        {
            callBack?.Invoke(aSuccess,null);
        }
    }
}


public class VideoPlayerResponse : ResponseBase
{
    public List<VideoObj> videoObj;

    public string GetVideoUrl(string key)
    {
        foreach (var videoData in videoObj)
        {
            if (videoData.name == key)
            {
                return videoData.video_url;
            }
        }


        return string.Empty;
    }
    
}

public class VideoObj
{
    public string _id;
    public string name;
    public string video_url;

}