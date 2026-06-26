namespace BVMNScreenGuard;

internal static class AppLogger
{
    private static readonly string LogDirectory = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "BVMNScreenGuard");

    private static readonly string LogFilePath = Path.Combine(LogDirectory, "app.log");
    private static readonly object Lock = new();

    public static void Info(string context, string message)
    {
        Write("INFO", context, message);
    }

    public static void Error(string context, string message, Exception? ex = null)
    {
        var detail = ex is null ? message : $"{message} | {ex.GetType().Name}: {ex.Message}";
        Write("ERROR", context, detail);
        System.Diagnostics.Debug.WriteLine($"[BVMNScreenGuard][ERROR][{context}] {detail}");
    }

    private static void Write(string level, string context, string message)
    {
        try
        {
            lock (Lock)
            {
                Directory.CreateDirectory(LogDirectory);
                var line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{level}] [{context}] {message}";
                File.AppendAllText(LogFilePath, line + Environment.NewLine);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[BVMNScreenGuard] Khong ghi duoc log: {ex.Message}");
        }
    }
}
