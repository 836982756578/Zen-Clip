// Zen Clip - Language Helper (EN / TR)
// Developer: Serkan ŞENTÜRK
// Copyright © 2026 Serkan ŞENTÜRK. All Rights Reserved.

using System;
using System.Globalization;
using System.IO;

namespace ZenClip
{
    public static class Lang
    {
        private static string _current;
        private static readonly string _filePath;

        public static event Action LanguageChanged;

        static Lang()
        {
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string dir = Path.Combine(appData, "ZenClip");
            _filePath = Path.Combine(dir, "lang.txt");
            Load();
        }

        public static bool IsTr
        {
            get { return string.Equals(_current, "tr", StringComparison.OrdinalIgnoreCase); }
        }

        public static string Current
        {
            get { return IsTr ? "tr" : "en"; }
        }

        public static string T(string en, string tr)
        {
            return IsTr ? tr : en;
        }

        public static void Toggle()
        {
            _current = IsTr ? "en" : "tr";
            Save();
            Action handler = LanguageChanged;
            if (handler != null)
            {
                handler();
            }
        }

        private static void Load()
        {
            try
            {
                if (File.Exists(_filePath))
                {
                    string val = File.ReadAllText(_filePath).Trim().ToLowerInvariant();
                    if (val == "en" || val == "tr")
                    {
                        _current = val;
                        return;
                    }
                }
            }
            catch { }

            string uiLang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            _current = string.Equals(uiLang, "tr", StringComparison.OrdinalIgnoreCase) ? "tr" : "en";
        }

        private static void Save()
        {
            try
            {
                string dir = Path.GetDirectoryName(_filePath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }
                File.WriteAllText(_filePath, Current);
            }
            catch { }
        }
    }
}
