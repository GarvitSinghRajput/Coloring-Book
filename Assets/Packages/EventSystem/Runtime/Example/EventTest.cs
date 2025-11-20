using System.Collections;
using System.Collections.Generic;
using Event;
using UnityEngine;

public class EventTest : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        CustomEvent.AddListener(CustomEventType.Test1 , Callback1);
        CustomEvent.AddListener< TestEvent , int>(TestEvent.Test2, Callback2);
        
        CustomEvent.EmitEvent(CustomEventType.Test1);
        CustomEvent.EmitEvent(CustomEventType.Test2, 2); 
    }

    private void Callback2(int arg1)
    {
        Debug.LogFormat("Callback2 {0}", arg1);
    }

    private void Callback1()
    {
        Debug.LogFormat("CallBack1 Called");
    }

}
