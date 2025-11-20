using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InternetChecker : MonoBehaviour
{
   [SerializeField] private GameObject popup;
   [SerializeField] private Text popupText;
   [SerializeField] private Text popupTextmsg;

   private void Start()
   {
        popup.SetActive(false);
      DontDestroyOnLoad(gameObject);
   }

   private void LateUpdate()
   {
      if (Application.internetReachability == NetworkReachability.NotReachable)
      {
         popup.SetActive(true);
         popupText.text = GameData.language == Language.English ? "Internet Disconnected!" : "인터넷이 끊겼습니다!";
         popupTextmsg.text = GameData.language == Language.English ? "Please check your internet connection." : "인터넷 연결을 확인하십시오.";
         
      }
      else
      {
         popup.SetActive(false);
      }
   }
}
