using StateMachine;
using UnityEngine;



public class MainMenu : IState
{
    private MainMenuUI _mainMenuState;
    
    public MainMenu(MainMenuUI mainMenuState)
    {
        this._mainMenuState =  mainMenuState;
       
    }

    public void Enter()
    {
        _mainMenuState.Setup();
        Debug.LogFormat("Entered main State");
    }

    public void Execute()
    {
        
    }

    public void Exit()
    {
        _mainMenuState.ClearSetup();
        Debug.LogFormat("Exit main State");
    }
}