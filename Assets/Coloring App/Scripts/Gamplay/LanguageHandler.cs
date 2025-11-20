
    using UnityEngine;
    using UnityEngine.Localization;
    using UnityEngine.Localization.Settings;

    public class LanguageHandler
    {
      
        public static void  ChangeLanguage(Locale loc)
        {
            var available = LocalizationSettings.AvailableLocales.Locales;
            for (var i = 0; i < available.Count; i++)
            {
                if(loc==available[i])
                {
                    var (id, language) = SwitchLanguage(i);
                    GameData.language = language;
                    PlayerPerfHandler.Save(PlayerPerfKey.ChooseLanguage,id);
                    LocalizationSettings.SelectedLocale = available[id];
                }
            }
        }

        public static void SetLanguage(int id)
        {
            var available = LocalizationSettings.AvailableLocales.Locales;
            Debug.Log(available.Count);
            LocalizationSettings.SelectedLocale = available[id];
            var  language = GetLanguage(id);
            GameData.language = language;
        }

        private static Language GetLanguage(int id)
        {
            switch (id)
            {
                case 0:
                    return Language.English;
                case 1:
                    return Language.Korean;
            }
            return Language.None;
        }

        private static (int id,Language language) SwitchLanguage(int i)
        {
            switch (i)
            {
                case 0:
                    return (1,Language.Korean);
                case 1:
                    return (0,Language.English);
            }

            return (-1,Language.None);
        }
    }
