using StateMachine;
using UnityEngine;

public class Settings : IState
{
    private SettingsUI _settingsState;
    
    public Settings(SettingsUI settingsState)
    {
        this._settingsState =  settingsState;
    }

    public void Enter()
    {
        _settingsState.Setup();
        Debug.LogFormat("Entered Settings State");
    }

    public void Execute()
    {
        
    }

    public void Exit()
    {
        _settingsState.ClearSetup();
        Debug.LogFormat("Exit main State");
    }
}