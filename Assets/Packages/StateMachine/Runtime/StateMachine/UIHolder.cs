using System;
using System.Collections.Generic;
using UnityEngine;

namespace StateMachine
{
    public class UIHolder : MonoBehaviour
    {
        
        public UIBase[]  UiRefrences;
         private Dictionary<int, UIBase> allUI = new Dictionary<int, UIBase>();
         private void Awake()
        {
            foreach (var uiBase in UiRefrences)
            {
                uiBase.InitializeUIState();
               
                allUI.Add(uiBase.UIState, uiBase);
            }
        }

        public T GetUI<T,TU>(TU state)
        {
            int key =  (int) Convert.ChangeType(state, typeof(int));
            allUI.TryGetValue( key, out var uiBase);

            if (uiBase == null)
            {
                Debug.LogErrorFormat("Could Not find the UI component for the state {0}", state);
               
            }
            return   (T) Convert.ChangeType(uiBase, typeof(T));

        }
        
    }
}