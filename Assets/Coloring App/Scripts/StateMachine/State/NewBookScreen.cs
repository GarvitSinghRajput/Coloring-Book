using System.Collections;
using System.Collections.Generic;
using StateMachine;
using UnityEngine;

public class NewBookScreen : IState
{
    private readonly BookScreenUI bookScreenUI;

    public NewBookScreen(BookScreenUI bookScreenUI)
    {
        this.bookScreenUI = bookScreenUI;
    }

    public void Enter()
    {
        bookScreenUI.Setup();
    }

    public void Execute()
    {
        
    }

    public void Exit()
    {
        bookScreenUI.ClearSetup();
    }
}
