using System;
using System.Collections.Generic;
using UnityEngine;

namespace StateMachine
{

    public abstract class StateControllerBase : MonoBehaviour
    {
        private readonly StateMachine stateMachine = new StateMachine();
        [SerializeField] private UIHolder uiHolder;
        protected T GetUI<T,TU>(TU state) => uiHolder.GetUI<T,TU>(state);
        private readonly Dictionary<int, IState> allStates = new Dictionary<int, IState>();

        protected  void InitializeStateController()
        {
            SearchForMissingComponent();
            CheckForMissingComponent();
            AddNewState();
        }

        
        
        protected void CreateClass<T,TU, TV>(T newClass, TV state ,TU ui)
        {
            newClass = (T)Activator.CreateInstance(typeof(T), ui);
            AddStateDictionary(state, (IState) newClass);
            
        }
        
        private void AddStateDictionary<T>(T type, IState state)
        {
            int key =  (int) Convert.ChangeType(type, typeof(int));
            allStates.Add(key,state);
        }

        
    private void CheckForMissingComponent()
        {
            if (uiHolder == null)
            {
                Debug.LogError("UI HOLDER NOT FOUND");
            }
        }

        private void SearchForMissingComponent()
        {
            if (uiHolder == null)
            {
                uiHolder = FindObjectOfType<UIHolder>();
            }
        }

        protected virtual void AddNewState()
        {
            
        }
        
        protected virtual void ChangeState<T>(T newState)
        {
            int key =  (int) Convert.ChangeType(newState, typeof(int));
            allStates.TryGetValue(key, out var newIState);

            if (newIState == null)
            {
                Debug.LogErrorFormat("CouldNot Find the State {0}", newState);
                return;
            }
            stateMachine.ChangeState(newIState);

        }

        protected virtual void SwitchPreviousState()
        {
            stateMachine.SwitchToPreviousState();
        }
        
    }
}