using System.Collections;
using System.Collections.Generic;
using StateMachine;
using UnityEngine;

public class SignUpScreen : IState
{
    private readonly SignUpUI _signUpUI;

    public SignUpScreen(SignUpUI signUpUI)
    {
      _signUpUI = signUpUI;
    }

    public void Enter()
    {
        _signUpUI.Setup();
    }

    public void Execute()
    {
        
    }

    public void Exit()
    {
        _signUpUI.ClearSetup();
    }
}
