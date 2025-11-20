using StateMachine;
using UnityEngine;






public class MainMenuUI : UIBase  
{
     [SerializeField]  private NewEnum2 _newEnum;

     public override void InitializeUIState()
     {
         base.InitializeUIState();
         CastEnum(_newEnum);
     }

}