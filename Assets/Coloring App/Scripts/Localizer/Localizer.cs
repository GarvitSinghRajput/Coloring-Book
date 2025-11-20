using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization;

public class Localizer : MonoBehaviour
{
    public Locale english;
    public Locale korean;

    private IEnumerator Start()
    {
        
        var init = LocalizationSettings.InitializationOperation;
        init.Completed += a =>
        {
            Debug.Log("Init Completed : "+a.IsDone +"  |  "+a.Status);
            SetLocale(english);
            Invoke(nameof(SetKoreanLocale),1f);
            //SetLocale(english);
            
        };
            yield return init;
//        Debug.Log("Returned Init : "+init.Result+"\nInit Status : "+init.Status);
    }

    private void SetKoreanLocale()
    {
        SetLocale(korean);
    }
    

    public void SetLocale(Locale _language)
    {
        //LocalizationSettings.SelectedLocale = english;
       // LocalizationSettings.SelectedLocale = korean;
        
        if (_language == english)
        {
            GameData.language = Language.English;
        }
        else if (_language == korean)
        {
            GameData.language = Language.Korean;
        }
        //LocalizationSettings.SelectedLocale = _language;
        LocalizationSettings.Instance.SetSelectedLocale(_language);
        
        Debug.Log("Selected language : "+LocalizationSettings.SelectedLocale);
        //Debug.Log("Gamedata language Name: "+GameData.language);
    }
}
