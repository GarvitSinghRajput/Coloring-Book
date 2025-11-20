using System.Collections;
using System.Collections.Generic;
using StateMachine;
using UnityEngine;

public class LoginScreen : IState
{
    private readonly LoginScreenUI _loginScreenUI;

    public LoginScreen(LoginScreenUI loginScreenUI)
    {
        _loginScreenUI = loginScreenUI;
    }

    public void Enter()
    {
        _loginScreenUI.Setup();
    }

    public void Execute()
    {
        
    }

    public void Exit()
    {
        _loginScreenUI.ClearSetup();
    }
}
