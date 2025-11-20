using System.Collections;
using System.Collections.Generic;
using StateMachine;
using UnityEngine;

public class AddUserDetail : IState
{
    private readonly AddUserDetailUI _addUserDetailUI;

    public AddUserDetail(AddUserDetailUI addUserDetailUI)
    {
        _addUserDetailUI = addUserDetailUI;
    }

    public void Enter()
    {
        _addUserDetailUI.Setup();
    }

    public void Execute()
    {
        
    }

    public void Exit()
    {
        _addUserDetailUI.ClearSetup();
    }
}
