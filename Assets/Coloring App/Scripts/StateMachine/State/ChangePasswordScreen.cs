using System.Collections;
using System.Collections.Generic;
using StateMachine;
using UnityEngine;

public class ChangePasswordScreen : IState
{
    private readonly ChangePasswordUI _changePasswordUI;

    public ChangePasswordScreen(ChangePasswordUI changePasswordUI)
    {
        _changePasswordUI = changePasswordUI;
    }

    public void Enter()
    {
        _changePasswordUI.Setup();
    }

    public void Execute()
    {
        
    }

    public void Exit()
    {
        _changePasswordUI.ClearSetup();
    }
}
