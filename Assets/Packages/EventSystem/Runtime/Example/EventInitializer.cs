using UnityEngine;

namespace Event
{
    public class EventInitializer : MonoBehaviour
    {
      private  readonly EventHandlerCustom eventHandlerCustom = new EventHandlerCustom();
        private void Awake()
        {
            eventHandlerCustom.InitializeEvent();
        }
    }
}