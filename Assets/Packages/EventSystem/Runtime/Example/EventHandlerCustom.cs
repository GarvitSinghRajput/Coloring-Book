

namespace Event
{
    public  class EventHandlerCustom  : CustomEvent  , IEventHandler
    {


        private static Callback TestEvent;
        private static Callback<int> TestEvent2;


        private void Start()
        {
             InitializeEvent();   
        }


        public void InitializeEvent()
        {
            AddEvents(Event.TestEvent.Test1, TestEvent);
            AddEvents(Event.TestEvent.Test2,TestEvent2);
        }
    }
}