using System.Text.Json;

namespace BVMNScreenGuard;

internal sealed class AppSettingsData
{
    public HotkeyBinding Hotkey { get; set; } = HotkeyBinding.CreateDefault();
    public bool StartWithWindows { get; set; }
}

internal static class AppSettings
{
    private static readonly string SettingsDirectory = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "BVMNScreenGuard");

    private static readonly string SettingsFilePath = Path.Combine(SettingsDirectory, "settings.json");

    public static AppSettingsData Load()
    {
        try
        {
            if (!File.Exists(SettingsFilePath))
            {
                return new AppSettingsData();
            }

            var json = File.ReadAllText(SettingsFilePath);
            var settings = JsonSerializer.Deserialize<AppSettingsData>(json);
            if (settings is null)
            {
                return new AppSettingsData();
            }

            if (settings.Hotkey is null || !settings.Hotkey.IsValid())
            {
                settings.Hotkey = HotkeyBinding.CreateDefault();
            }

            return settings;
        }
        catch (Exception ex)
        {
            AppLogger.Error("AppSettings", "Loi khi doc cai dat", ex);
            return new AppSettingsData();
        }
    }

    public static void Save(AppSettingsData settings)
    {
        try
        {
            Directory.CreateDirectory(SettingsDirectory);
            var json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(SettingsFilePath, json);
            AppLogger.Info("AppSettings", "Da luu cai dat");
        }
        catch (Exception ex)
        {
            AppLogger.Error("AppSettings", "Loi khi luu cai dat", ex);
            throw;
        }
    }

    public static HotkeyBinding LoadHotkey() => Load().Hotkey;

    public static void SaveHotkey(HotkeyBinding hotkey)
    {
        var settings = Load();
        settings.Hotkey = hotkey;
        Save(settings);
        AppLogger.Info("AppSettings", $"Da luu phim tat: {hotkey.DisplayName}");
    }

    public static void SaveStartWithWindows(bool enabled)
    {
        var settings = Load();
        settings.StartWithWindows = enabled;
        Save(settings);
    }
}
