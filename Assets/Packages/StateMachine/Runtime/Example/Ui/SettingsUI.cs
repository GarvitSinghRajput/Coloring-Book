using StateMachine;
using UnityEngine;




public class SettingsUI : UIBase
{

    public NewEnum2 UIstate;

    public override void InitializeUIState()
    {
        base.InitializeUIState();
        CastEnum(UIstate);
    }

  
    


    
}