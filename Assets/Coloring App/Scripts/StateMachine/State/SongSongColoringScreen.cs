using System.Collections;
using System.Collections.Generic;
using StateMachine;
using UnityEngine;

public class SongSongColoringScreen : IState
{
    private readonly SongSongColoringUIVideoPlayer songSongColoringUIVideoPlayer;

    public SongSongColoringScreen(SongSongColoringUIVideoPlayer songSongColoringUIVideoPlayer)
    {
        this.songSongColoringUIVideoPlayer = songSongColoringUIVideoPlayer;
    }

    public void Enter()
    {
        songSongColoringUIVideoPlayer.Setup();
    }

    public void Execute()
    {
        
    }

    public void Exit()
    {
        songSongColoringUIVideoPlayer.ClearSetup();
    }
}
