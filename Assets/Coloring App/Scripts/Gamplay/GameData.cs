
using System;
using System.Collections.Generic;
using UnityEngine.Video;

    public enum Language
    {
        English,
        Korean,
        None
    }

    public static class GameData
    {
        public static Language language=Language.English;
        public static VideoPlayerResponse videoPlayerResponse;
        public static string clip;
        public static UIEnums LastState = UIEnums.MainMenu;
        public static UIEnums PreLastState = UIEnums.MainMenu;
        public static bool IsFromGamePlay = false;

        public static string VideoTitle;
        public static LoginResponse UserData;
        public static CurrentBookSelected currentBookSelected;

        public static string StoryBookID;

        public static Result characterDrawingData;
        public static Result characterStickerData;
        public static string currentCharacterDrawingID = string.Empty;
        public static string currentStickerDrawingID = string.Empty;
        public static string lastSavedData = String.Empty;

        public static List<GetPage> storyPages = new List<GetPage>();
        public static bool returnToDrawingSelection = false;
        public static bool returnToFrogBook = false;
        public static bool returnToRabbitBook = false;
        public static bool returnToStoryBook = false;
        public static bool returnToStickerBook = false;

        public static bool isMusicMuted = false;

    }


public enum CurrentBookSelected
{
    NewBook,
    BestBook,
    MyBook,
}
