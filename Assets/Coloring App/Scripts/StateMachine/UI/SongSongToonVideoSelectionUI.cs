using System;
using System.Collections;
using System.Collections.Generic;
using Coloring_App.Scripts.StateMachine.Enums;
using Event;
using StateMachine;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

[Serializable]
public class VideoButtonData
{
    public Button selectionBtn;
    public string KeyName;
}


public class SongSongToonVideoSelectionUI : UIBase
{
    [SerializeField] private UIEnums stateEnum;
    [SerializeField] private Button birthofGodzillaButton;
    [SerializeField] private Button starFishButton;
    [SerializeField] private Button gossipSoli;
    [SerializeField] private Button recklessly;
    [SerializeField] private Button villinious;
    [SerializeField] private Button flowringMoney;

    
    
    [SerializeField] private Button backButton;
    [SerializeField] private VideoClip[] videoClips;

    [SerializeField] private string[] videoClipsUrl;
    [SerializeField] private ControlWebView controlWebView;
    [SerializeField,NonReorderable] private VideoButtonData[] videoButtonData;
    [SerializeField] private AudioSource audioSource;

    [SerializeField] private string[] englishTitles;
    [SerializeField] private string[] koreanTitles;
    
    public override void InitializeUIState()
    {
        base.InitializeUIState();
        CastEnum(stateEnum);
    }

    public override void Setup()
    {
        base.Setup();
        if(!audioSource.isPlaying && !GameData.isMusicMuted)
            audioSource.Play();

    }

    public override void AddListener()
    {
        SoundFxManager.PlaySfx?.Invoke(ClipEnum.ButtonClick);
        base.AddListener();
        birthofGodzillaButton.onClick.AddListener(() =>  VideoPlay(0 ));
        starFishButton.onClick.AddListener(() =>  VideoPlay(1 ));
        gossipSoli.onClick.AddListener(() =>  VideoPlay(2 ));
        recklessly.onClick.AddListener(() =>  VideoPlay(3 ));
        villinious.onClick.AddListener(() =>  VideoPlay(4 ));
        flowringMoney.onClick.AddListener(() =>  VideoPlay(5 ));

  /*      foreach (var videoButton in videoButtonData)
        {
            videoButton.selectionBtn.onClick.RemoveAllListeners();
            videoButton.selectionBtn.onClick.AddListener((() => VideoSelected(CharacterType.Godziller, videoButton.KeyName)));
        }*/
        
        backButton.onClick.AddListener(OnClickBackButton);
    }

    public override void RemoveListener()
    {
        base.RemoveListener();

        foreach (var videoButton in videoButtonData)
        {
            videoButton.selectionBtn.onClick.RemoveAllListeners();
        }
        
        backButton.onClick.RemoveListener(OnClickBackButton);
    }


    // public void VideoPlay(int clipID)
    // {
    //     GameData.clip = videoClips[clipID];
    //     CustomEvent.EmitEvent(EventEnum.ChangeState,UIEnums.SongSongColoringVideo);
    // }
    public void VideoPlay( int index)
    {
        audioSource.Stop();
        GameData.clip = videoClipsUrl[index];
        GameData.VideoTitle = GameData.language == Language.English ? englishTitles[index] : koreanTitles[index];
        // controlWebView.Url = clipID;
        // StartCoroutine(controlWebView.OnVideoPlay());
        CustomEvent.EmitEvent(EventEnum.ChangeState,UIEnums.SongSongColoringVideo);
    }


    public void VideoSelected( CharacterType characterType , string clipID)
    {
        DrawingData.currentType = characterType;
        DrawingData.VideoKey = clipID;
        CustomEvent.EmitEvent(EventEnum.ChangeState,UIEnums.SongSongColoringVideo);
    }

    public void OnClickBackButton()
    {
        SoundFxManager.PlaySfx?.Invoke(ClipEnum.ButtonClick);
        //audioSource.Play();
        CustomEvent.EmitEvent(EventEnum.ChangeState,UIEnums.MainMenu);
    }
}
