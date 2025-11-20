using System;
using System.Collections.Generic;
using UnityEngine;

namespace Event
{
    public interface IEventHandler
    {
        void InitializeEvent();
    }
    
    public abstract  class CustomEvent : MonoBehaviour
    {
        private static Dictionary<int, Delegate> allEvents = new Dictionary<int, Delegate>();
        
        protected void AddEvents<T>(T eventType, Delegate callback)
        {
            int key =  (int) Convert.ChangeType(eventType, typeof(int));
          allEvents.Add(key, callback);  
        }
        
        protected void RemoveEvents<T>(T eventType)
        {
            int key = (int) Convert.ChangeType(eventType, typeof(int));

            if (  allEvents.ContainsKey(key))
            {
                allEvents.Remove(key);
            }
        }
        
        
        #region EmitEvents

        public static void ClearAllEvents() 
        {
            allEvents.Clear();
        }
        
        public static void EmitEvent<T>( T  TU)
        {
           

            Delegate eventcall = null;

            
            int key =  (int) Convert.ChangeType(TU, typeof(int));
            
            allEvents.TryGetValue(key , out eventcall);

            if (eventcall != null)
            {
                Callback callback = eventcall as Callback;

                callback?.Invoke();
            }
        }

        public static void EmitEvent< TUS,T  >(TUS TU, T arg1)
        {
            

            Delegate eventcall = null;
            int key =  (int) Convert.ChangeType(TU, typeof(int));

            allEvents.TryGetValue(key, out eventcall);

            if (eventcall != null)
            {
                Callback<T> callback = eventcall as Callback<T>;
                //Debug.LogFormat("Callback {0}",eventcall.ToString());
                callback?.Invoke(arg1);
            }
        }

        public static void EmitEvent<TUS, T, T1 >(TUS TU, T arg1, T1 arg2)
        {
           

            Delegate eventcall = null;

            int key =  (int) Convert.ChangeType(TU, typeof(int));
            
            allEvents.TryGetValue(key, out eventcall);

            if (eventcall != null)
            {
                Callback<T, T1> callback = eventcall as Callback<T, T1>;

                callback?.Invoke(arg1, arg2);
            }
        }

        public static void EmitEvent<TUS, T, T1, T2>(TUS TU, T arg1, T1 arg2, T2 arg3)
        {
            

            Delegate eventcall = null;
            
            int key =  (int) Convert.ChangeType(TU, typeof(int));

            allEvents.TryGetValue(key, out eventcall);

            if (eventcall != null)
            {
                Callback<T, T1, T2> callback = eventcall as Callback<T, T1, T2>;

                callback?.Invoke(arg1, arg2, arg3);
            }
        }

        public static void EmitEvent<TUS, T, T1, T2, T3 >(TUS TU, T arg1, T1 arg2, T2 arg3, T3 arg4)
        {
           

            Delegate eventcall = null;
            
            int key =  (int) Convert.ChangeType(TU, typeof(int));

            allEvents.TryGetValue(key, out eventcall);

            if (eventcall != null)
            {
                Callback<T, T1, T2, T3> callback = eventcall as Callback<T, T1, T2, T3>;

                callback?.Invoke(arg1, arg2, arg3, arg4);
            }
        }

        #endregion

        #region AddListener

        public static   void AddListener<T>(T eventType, Callback handler) {
                
            int key =  (int) Convert.ChangeType(eventType, typeof(int));
            var currentEvent = allEvents[key];
            currentEvent  =  (Callback)allEvents[key] + handler;
            allEvents[key] = currentEvent;
        }
          
        public   static  void AddListener<TU,T>(TU eventType, Callback<T> handler) {
            
            int key =  (int) Convert.ChangeType(eventType, typeof(int));
            var currentEvent = allEvents[key];
            currentEvent  =  (Callback<T>)allEvents[key] + handler;
            allEvents[key] = currentEvent;
        }
            
        public   static  void AddListener< TU,T,U>(TU eventType, Callback<T,U> handler) {
            
            int key =  (int) Convert.ChangeType(eventType, typeof(int));
            var currentEvent = allEvents[key];
            currentEvent  =  (Callback<T,U>)allEvents[key] + handler;
            allEvents[key] = currentEvent;
        }
        public   static  void AddListener<TU, T,U,V>(TU eventType, Callback<T,U,V> handler) {
            
            int key =  (int) Convert.ChangeType(eventType, typeof(int));
            var currentEvent = allEvents[key];
            currentEvent  =  (Callback<T,U,V>)allEvents[key] + handler;
            allEvents[key] = currentEvent;
        }
            
        public   static  void AddListener< TU,T,U,V,W>(TU eventType, Callback<T,U,V,W> handler) {
            
            int key =  (int) Convert.ChangeType(eventType, typeof(int));
            
            var currentEvent = allEvents[key];
            currentEvent  =  (Callback<T,U,V,W>)allEvents[key] + handler;
            allEvents[key] = currentEvent;
        }

        #endregion

        #region RemoveListener

        public static void RemoveListener<TU>(TU eventType, Callback handler) {
            
            int key =  (int) Convert.ChangeType(eventType, typeof(int));
            var currentEvent = allEvents[key];
            currentEvent  =  (Callback)allEvents[key] - handler;
            allEvents[key] = currentEvent;
        }
     
             
        public static void RemoveListener<TU,T>(TU eventType, Callback<T> handler) {
            
            int key =  (int) Convert.ChangeType(eventType, typeof(int));
            var currentEvent = allEvents[key];
            currentEvent  =  (Callback<T>)allEvents[key] - handler;
            allEvents[key] = currentEvent;
        }

     
             
        public static void RemoveListener<TU,T,U>(TU eventType, Callback<T,U> handler) {
            
            int key =  (int) Convert.ChangeType(eventType, typeof(int));
            var currentEvent = allEvents[key];
            currentEvent  =  (Callback<T,U>)allEvents[key] - handler;
            allEvents[key] = currentEvent;
        }
             
        public static void RemoveListener<TU,T,U,V>(TU eventType, Callback<T,U,V> handler) {
            
              int key =  (int) Convert.ChangeType(eventType, typeof(int));
            var currentEvent = allEvents[key];
            currentEvent  =  (Callback<T,U,V>)allEvents[key] - handler;
            allEvents[key] = currentEvent;
        }
             
        public static void RemoveListener<TU,T,U,V,W>(TU eventType, Callback<T,U,V,W> handler) {
            
            int key =  (int) Convert.ChangeType(eventType, typeof(int));

            var currentEvent = allEvents[key];
            currentEvent  =  (Callback<T,U,V,W>)allEvents[key] - handler;
            allEvents[key] = currentEvent;
        }

        #endregion


    }
}