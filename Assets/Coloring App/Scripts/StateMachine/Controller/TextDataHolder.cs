using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
using UnityEngine.UI;
using Newtonsoft.Json;
using Unity.VisualScripting;


public class TextDataHolder : MonoBehaviour//,IDragHandler
{
    [SerializeField] private TMP_InputField inputField;
    [HideInInspector]public TransformData transformData;

    [SerializeField] private RectTransform _rectTransform;
    private float xPos, yPos;

    public void SwitchParent(Transform _parentToSet)
    {
        xPos = _rectTransform.localPosition.x;
        yPos = _rectTransform.localPosition.y;
        
        transform.SetParent(_parentToSet);
        transform.localPosition = new Vector3(xPos,yPos,0f);
        transform.rotation = Quaternion.identity;
        transform.localScale = Vector3.one;
    }

    public void SetInputText(string text)
    {
        inputField.text = text;
    }

    
    
    // public void OnDrag(PointerEventData pointerEventData)
    // {
    //     transform.position = pointerEventData.position;
    // }

    public TransformData MakeTransformData()
    {
        var transform1 = transform;
        var tData = new TransformData(transform1.position, transform1.localScale, transform1.rotation,inputField.text);
        transformData = tData;
        return tData;
        
    }
}


[Serializable]
public class TransformData
{
    public Vector3 position;
    public Vector3 localScale;
    public Quaternion rotation;
    public string inputText;

    public TransformData(Vector3 position, Vector3 localScale, Quaternion rotation,string _input)
    {
        this.position = position;
        this.localScale = localScale;
        this.rotation = rotation;
        inputText = _input;
    }
}

[Serializable]
public class TextDatas
{
    public List<TransformData> textData = new();
}