using System;
using System.Configuration;
using System.Drawing;
using System.Windows.Forms;
using OpenPOS.Logging;

namespace OpenPOS.UI
{
    public enum ThemeMode
    {
        Dark,
        Light,
        System
    }

    public static class ThemeService
    {
        private const string ConfigKey = "ThemeMode";
        private const string DefaultMode = "Dark";
        
        public static event Action<ThemeMode> ThemeChanged;

        private static ThemeMode _currentMode = ThemeMode.Dark;
        private static bool _initialized = false;

        public static ThemeMode CurrentMode => _currentMode;

        public static void Initialize()
        {
            if (_initialized) return;
            
            try
            {
                var saved = ConfigurationManager.AppSettings[ConfigKey];
                if (Enum.TryParse<ThemeMode>(saved, out var mode))
                {
                    _currentMode = mode;
                }
                else
                {
                    _currentMode = ThemeMode.Dark;
                }
            }
            catch
            {
                _currentMode = ThemeMode.Dark;
            }

            _initialized = true;
            ApplyTheme(_currentMode);
        }

        public static void SetTheme(ThemeMode mode)
        {
            if (_currentMode == mode) return;

            _currentMode = mode;
            SaveTheme(mode);
            ApplyTheme(mode);
            ThemeChanged?.Invoke(mode);
            
            SerilogHelper.Logger?.Information("Tema cambiado a: {Mode}", mode);
        }

        public static void ToggleTheme()
        {
            var newMode = _currentMode == ThemeMode.Dark ? ThemeMode.Light : ThemeMode.Dark;
            SetTheme(newMode);
        }

        private static void SaveTheme(ThemeMode mode)
        {
            try
            {
                var config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
                var settings = config.AppSettings.Settings;
                
                if (settings[ConfigKey] == null)
                {
                    settings.Add(ConfigKey, mode.ToString());
                }
                else
                {
                    settings[ConfigKey].Value = mode.ToString();
                }
                
                config.Save(ConfigurationSaveMode.Modified);
                ConfigurationManager.RefreshSection("appSettings");
            }
            catch (Exception ex)
            {
                SerilogHelper.Logger?.Error(ex, "Error guardando preferencia de tema");
            }
        }

        private static void ApplyTheme(ThemeMode mode)
        {
            switch (mode)
            {
                case ThemeMode.Dark:
                    Theme.Enable();
                    Theme.EnableDarkShell();
                    break;
                case ThemeMode.Light:
                    Theme.Enable();
                    // Desactivar dark shell para modo claro
                    DisableDarkShell();
                    break;
                case ThemeMode.System:
                    // Detectar preferencia del sistema
                    var isDark = IsSystemDarkMode();
                    if (isDark)
                    {
                        Theme.Enable();
                        Theme.EnableDarkShell();
                    }
                    else
                    {
                        Theme.Enable();
                        DisableDarkShell();
                    }
                    break;
            }

            // Forzar actualización de todas las formas abiertas
            ForceRefreshAllForms();
        }

        private static void DisableDarkShell()
        {
            // No hay método público para deshabilitar, pero podemos forzar colores claros
            // La próxima vez que se aplique el tema, usará colores claros
            typeof(Theme).GetField("_darkShell", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic)
                ?.SetValue(null, false);
        }

        private static bool IsSystemDarkMode()
        {
            try
            {
                // Detectar tema del sistema Windows 10/11
                using (var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
                {
                    if (key != null)
                    {
                        var value = key.GetValue("AppsUseLightTheme");
                        if (value is int intValue)
                        {
                            return intValue == 0; // 0 = Dark, 1 = Light
                        }
                    }
                }
            }
            catch
            {
                // Ignore registry errors
            }
            
            return true; // Default to dark
        }

        private static void ForceRefreshAllForms()
        {
            foreach (Form form in Application.OpenForms)
            {
                if (form != null)
                {
                    Theme.Apply(form);
                    if (_currentMode == ThemeMode.Dark)
                    {
                        Theme.ApplyShell(form);
                    }
                }
            }
        }

        // Método de conveniencia para obtener colores según tema actual
        public static Color GetBackgroundColor()
        {
            return _currentMode == ThemeMode.Dark ? Theme.ShellCanvas : Color.White;
        }

        public static Color GetSurfaceColor()
        {
            return _currentMode == ThemeMode.Dark ? Theme.ShellChrome : Color.FromArgb(246, 248, 252);
        }

        public static Color GetTextColor()
        {
            return _currentMode == ThemeMode.Dark ? Theme.ShellText : Color.FromArgb(33, 37, 41);
        }

        public static Color GetMutedColor()
        {
            return _currentMode == ThemeMode.Dark ? Theme.ShellMuted : Color.FromArgb(70, 81, 95);
        }
    }
}