using System;
using UnityEngine;


namespace StateMachine
{
    public class StateControllerExample : StateControllerBase
    {
       
       
        
        
        private MainMenu mainMenu = null;
        private Settings settings = null;


        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                ChangeState(NewEnum.state1);
            }

            if (Input.GetKeyDown(KeyCode.LeftAlt))
            {
                ChangeState(NewEnum.state2);
            }
        }


        private void Start()
        {
            InitializeStateController();
            ChangeState(NewEnum.state1);
            
        }

        protected override  void AddNewState()
        {
            
             CreateClass(mainMenu, NewEnum2.state12, GetUI<MainMenuUI,NewEnum2>(NewEnum2.state12));
             CreateClass(settings, NewEnum2.state22, GetUI<SettingsUI,NewEnum2>(NewEnum2.state22));

        }

 

        
    }
}