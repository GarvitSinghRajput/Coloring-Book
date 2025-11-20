using System.Collections;
using System.Collections.Generic;
using StateMachine;
using UnityEngine;
using UnityEngine.UI;

public class GamePlayUI : UIBase
{
   [SerializeField] private UIEnums stateEnum;

   public Button painIcon;
    
    public override void InitializeUIState()
    {
        base.InitializeUIState();
        CastEnum(stateEnum);
    }

    public override void AddListener()
    {
        base.AddListener();
    }

    public override void RemoveListener()
    {
        base.RemoveListener();
    }

   
    
    
}
