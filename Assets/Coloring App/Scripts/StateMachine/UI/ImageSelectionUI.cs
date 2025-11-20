using System.Collections;
using System.Collections.Generic;
using StateMachine;
using UnityEngine;

public class ImageSelectionUI : UIBase
{
   [SerializeField] private UIEnums stateEnum;
    
    public override void InitializeUIState()
    {
        base.InitializeUIState();
        CastEnum(stateEnum);
    }
}
