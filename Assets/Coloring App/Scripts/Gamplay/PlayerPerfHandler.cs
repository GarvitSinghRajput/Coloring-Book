using System;
using UnityEngine;


    public static class PlayerPerfHandler
    {
        public static void Save(string key, string data)
        {
            PlayerPrefs.SetString(key,data);
            PlayerPrefs.Save();
        }
        public static void Save(string key, int data)
        {
            PlayerPrefs.SetInt(key,data);
            PlayerPrefs.Save();
        }
        public static void Save(string key, float data)
        {
            PlayerPrefs.SetFloat(key,data);
            PlayerPrefs.Save();
            PlayerPrefs.HasKey(key);
        }

        public static (bool hasKey,string data) GetString(string key)
        {
            var hasKey = PlayerPrefs.HasKey(key);
            return hasKey ? (true,  PlayerPrefs.GetString(key)) : (false,string.Empty);
        }
        public static (bool hasKey,int data) GetInt(string key)
        {
            var hasKey = PlayerPrefs.HasKey(key);
            return hasKey ? (true,  PlayerPrefs.GetInt(key)) : (false,-1);
        }
        public static (bool hasKey,float data) GetFloat(string key)
        {
            var hasKey = PlayerPrefs.HasKey(key);
            return hasKey ? (true,  PlayerPrefs.GetFloat(key)) : (false,-1);
        }

    }
    public static class PlayerPerfKey
    {
        public const string LoginToken="LOGIN_TOKEN";
        public const string ChooseLanguage = "LANGUAGE";
        public const string UserData = "UserData";
        public const string UserName = "name";
        public const string UserMail = "UserMail";
        public const string UserAge = "UserAge";
        public const string BookApprovedDenied = "BookApprovedDenied";
        public const string YellowBookTitle = "YellowBookTitle";
        public const string StickerDrawingCount = "StickerDrawingCount";
    }
