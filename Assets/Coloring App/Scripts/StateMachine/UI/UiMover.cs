using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class UiMover : MonoBehaviour, IDragHandler
{
    [SerializeField] private Transform parentPivot;
    
    public void OnDrag(PointerEventData pointerEventData)
    {
        parentPivot.position = pointerEventData.position;
    }
}
