using System.Collections;
using System.Collections.Generic;
using StateMachine;
using UnityEngine;




public class PinkBoxScreen : IState
{
    private readonly PinkboxUI _pinkboxUI;

    public PinkBoxScreen(PinkboxUI pinkboxUI)
    {
        _pinkboxUI = pinkboxUI;
    }

    public void Enter()
    {
        _pinkboxUI.Setup();
    }

    public void Execute()
    {
        
    }

    public void Exit()
    {
        _pinkboxUI.ClearSetup();
    }
}

