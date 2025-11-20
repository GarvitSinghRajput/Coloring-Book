using Coloring_App.Scripts.StateMachine.Enums;
using UnityEngine.Video;

public static class DrawingData
{
    public static DrawingCharacterData drawingCharacterData;
    public static CharacterType currentType;
    public static string VideoKey;
    public static DrawingType DrawingType;
    public static string drawingJsonData;
}

public enum DrawingType
{
    Normal,
    YellowMyStory,
    TaleBook,
    PurpleMyBook
    
}