using System.Collections;
using System.Collections.Generic;
using StateMachine;
using UnityEngine;

public class EndSessionScreen : IState
{
    private readonly EndSessionUI _endSessionUI;

    public EndSessionScreen(EndSessionUI endSessionUI)
    {
        _endSessionUI = endSessionUI;
    }

    public void Enter()
    {
        _endSessionUI.Setup();
    }

    public void Execute()
    {
        
    }

    public void Exit()
    {
        _endSessionUI.ClearSetup();
    }
}
