using System.Collections;
using System.Collections.Generic;
using StateMachine;
using UnityEngine;


public class MainMenuScreen : IState
{
    private readonly MainMenuUI _mainMenuUI;

    public MainMenuScreen(MainMenuUI mainMenuUI)
    {
        _mainMenuUI = mainMenuUI;
    }

    public void Enter()
    {
        _mainMenuUI.Setup();
    }

    public void Execute()
    {
        
    }

    public void Exit()
    {
        _mainMenuUI.ClearSetup();
    }

    
}
