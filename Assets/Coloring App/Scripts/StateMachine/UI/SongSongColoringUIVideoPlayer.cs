using System;
using System.Collections;
using System.Collections.Generic;
using Event;
using StateMachine;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
using UnityEngine.Video;
using Button = UnityEngine.UI.Button;

public class SongSongColoringUIVideoPlayer : UIBase
{
    [SerializeField] private UIEnums stateEnum;
    [SerializeField] private Button backButton;
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private Button playPauseButton;
    [SerializeField] private bool isPlay = true;
    [SerializeField] private Button invisibleButton;
    [SerializeField] private ControlWebView webViewObj;

    [SerializeField] private Text videoTitle;


    public override void InitializeUIState()
    {
        base.InitializeUIState();
        CastEnum(stateEnum);
    }
    
    public override void Setup()
    {
        webViewObj.gameObject.SetActive(true);
        videoPlayer.url = GameData.clip;
        videoTitle.text = GameData.VideoTitle;
       // videoPlayer.clip = GameData.videoPlayerResponse.GetVideoUrl(DrawingData.VideoKey);
        base.Setup();
    }

    public override void AddListener()
    {
        base.AddListener();
        backButton.onClick.AddListener(OnClickBackButton);
        playPauseButton.onClick.AddListener(OnClickPlayPauseButton);
        invisibleButton.onClick.AddListener(OnClickInvisibleButton);
    }

    public override void RemoveListener()
    {
        base.RemoveListener();
        backButton.onClick.RemoveListener(OnClickBackButton);
        playPauseButton.onClick.RemoveListener(OnClickPlayPauseButton);
        invisibleButton.onClick.RemoveListener(OnClickInvisibleButton);
    }

    public void OnClickBackButton()
    {
        SoundFxManager.PlaySfx?.Invoke(ClipEnum.ButtonClick);
        StopCoroutine(webViewObj.OnVideoPlay());
        webViewObj.gameObject.SetActive(false);
        webViewObj.OnCloseWebView();
        var tex= videoPlayer.targetTexture;
        tex.Release();
        videoPlayer.clip = null;
        OnClickInvisibleButton();
        CustomEvent.EmitEvent(EventEnum.ChangeState, UIEnums.SongSongToonVideoScreen);
    }

    public void OnClickPlayPauseButton()
    {
        if (isPlay)
        {
            videoPlayer.Play();
            isPlay = false;
            playPauseButton.image.enabled = false;
            invisibleButton.image.enabled = true;
            Debug.Log("Data Lodded");
        }
    }
    
    public void OnClickInvisibleButton()
    {
        isPlay = true;
        videoPlayer.Pause();
        playPauseButton.image.enabled = true;
        invisibleButton.image.enabled = false;
    }
}
