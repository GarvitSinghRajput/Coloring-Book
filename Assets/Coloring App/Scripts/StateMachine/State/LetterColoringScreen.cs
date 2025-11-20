using System.Collections;
using System.Collections.Generic;
using StateMachine;
using UnityEngine;

public class LetterColoringScreen : IState
{
    private readonly LetterColoringUI letterColoringUI;

    public LetterColoringScreen(LetterColoringUI letterColoringUI)
    {
        this.letterColoringUI = letterColoringUI;
    }

    public void Enter()
    {
        letterColoringUI.Setup();
    }

    public void Execute()
    {
        
    }

    public void Exit()
    {
        letterColoringUI.ClearSetup();
    }
}
