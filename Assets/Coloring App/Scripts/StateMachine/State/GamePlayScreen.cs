using System.Collections;
using System.Collections.Generic;
using StateMachine;
using UnityEngine;

public class GamePlayScreen : IState
{
    private readonly GamePlayUI _gamePlayUI;

    public GamePlayScreen(GamePlayUI gamePlayUI)
    {
        _gamePlayUI = gamePlayUI;
    }

    public void Enter()
    {
        _gamePlayUI.Setup();
    }

    public void Execute()
    {
        
    }

    public void Exit()
    {
        _gamePlayUI.ClearSetup();
    }
}
