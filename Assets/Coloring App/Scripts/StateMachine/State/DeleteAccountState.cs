using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using StateMachine;

public class DeleteAccountState : IState
{
    private readonly DeleteAccountUI deleteAccountUI;

    public DeleteAccountState(DeleteAccountUI deleteAccountUI)
    {
        this.deleteAccountUI = deleteAccountUI;
    }

    public void Enter()
    {
     deleteAccountUI.Setup();
    }

    public void Execute()
    {
    }

    public void Exit()
    {
        deleteAccountUI.ClearSetup();
    }
}
