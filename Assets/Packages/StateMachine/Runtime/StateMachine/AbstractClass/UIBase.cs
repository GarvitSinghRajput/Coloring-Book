using System;
using StateMachine;
using UnityEngine;

namespace StateMachine
{
    public abstract class UIBase : MonoBehaviour, IListener 
    {
        [SerializeField] private GameObject pivot;
        private int uiState;
        public int UIState => uiState;
        

        public virtual void Setup()
        {
            RemoveListener();
            AddListener();
            EnableObject(true);
        }


        public virtual void ClearSetup()
        {
            RemoveListener();
            EnableObject(false);
        }

        private void EnableObject(bool active)
        {
            pivot.SetActive(active);
        }


        public virtual void AddListener()
        {

        }

        public virtual void RemoveListener()
        {

        }


        public virtual void InitializeUIState()
        {
            ClearSetup();
        }
        public void CastEnum<T>(T state)
        {
            int stateKey = (int) Convert.ChangeType(state, typeof(int));
            uiState = stateKey;
        }
    }
}