using System.Collections;
using System.Collections.Generic;
using StateMachine;
using UnityEngine;

public class SongSongToonVideoScreen : IState
{
    private readonly SongSongToonVideoSelectionUI _songSongToonVideoSelectionUI;

    public SongSongToonVideoScreen(SongSongToonVideoSelectionUI songSongToonVideoSelectionUI)
    {
        _songSongToonVideoSelectionUI = songSongToonVideoSelectionUI;
    }

    public void Enter()
    {
        _songSongToonVideoSelectionUI.Setup();
    }

    public void Execute()
    {
        
    }

    public void Exit()
    {
        _songSongToonVideoSelectionUI.ClearSetup();
    }
}
