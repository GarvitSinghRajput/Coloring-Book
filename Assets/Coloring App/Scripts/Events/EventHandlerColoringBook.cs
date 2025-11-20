using Event;
using UnityEngine;

public class EventHandlerColoringBook : CustomEvent,IEventHandler
{
    private static Callback<UIEnums> changeState;
    private static Callback PreviousState;

    private void Awake()
    {
        InitializeEvent();
    }

    public void InitializeEvent()
    {
        AddEvents(EventEnum.ChangeState, changeState);
        AddEvents(EventEnum.PreviousState, PreviousState);
    }
}