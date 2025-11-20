using System.Collections;
using System.Collections.Generic;
using StateMachine;
using UnityEngine;

public class SettingScreen :IState
{
    private readonly SettingUI _settingUI;

    public SettingScreen(SettingUI settingUI)
    {
        _settingUI = settingUI;
    }

    public void Enter()
    {
        _settingUI.Setup();
    }

    public void Execute()
    {
        
    }

    public void Exit()
    {
        _settingUI.ClearSetup();
    }
}
