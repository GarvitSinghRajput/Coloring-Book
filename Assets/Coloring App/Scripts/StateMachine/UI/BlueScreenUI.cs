using System.Collections;
using System.Collections.Generic;
using StateMachine;
using UnityEngine;

public class BlueScreenUI : UIBase
{
    
    [SerializeField] private UIEnums stateEnum;


    public override void InitializeUIState()
    {
        base.InitializeUIState();
        CastEnum(stateEnum);
    }

    public override void AddListener()
    {
        base.AddListener();
    
    }

        
}
