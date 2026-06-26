using Microsoft.Win32;

namespace BVMNScreenGuard;

internal static class StartupManager
{
    private const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string RegistryValueName = "BVMNScreenGuard";

    public static bool IsEnabled()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKeyPath);
            var value = key?.GetValue(RegistryValueName) as string;
            return !string.IsNullOrWhiteSpace(value);
        }
        catch (Exception ex)
        {
            AppLogger.Error("StartupManager", "Loi khi kiem tra khoi dong cung Windows", ex);
            return false;
        }
    }

    public static void SetEnabled(bool enabled)
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKeyPath, writable: true)
                ?? throw new InvalidOperationException("Khong mo duoc khoa Registry Run");

            if (enabled)
            {
                var exePath = Application.ExecutablePath;
                key.SetValue(RegistryValueName, $"\"{exePath}\"");
                AppLogger.Info("StartupManager", $"Da bat khoi dong cung Windows: {exePath}");
            }
            else
            {
                key.DeleteValue(RegistryValueName, throwOnMissingValue: false);
                AppLogger.Info("StartupManager", "Da tat khoi dong cung Windows");
            }
        }
        catch (Exception ex)
        {
            AppLogger.Error("StartupManager", "Loi khi cap nhat khoi dong cung Windows", ex);
            throw;
        }
    }
}
