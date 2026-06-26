using System.Runtime.InteropServices;

namespace BVMNScreenGuard;

internal static class CursorHider
{
    private const int CursorSize = 32;
    private static bool _isHidden;

    public static void Hide()
    {
        if (_isHidden)
        {
            return;
        }

        var blankCursor = CreateBlankCursor();
        if (blankCursor == IntPtr.Zero)
        {
            var error = Marshal.GetLastWin32Error();
            AppLogger.Error("CursorHider", $"Khong tao duoc con tro trong suot, ma loi Win32: {error}");
            return;
        }

        var anyApplied = false;
        foreach (var id in NativeMethods.SystemCursorIds)
        {
            // SetSystemCursor chiem quyen va huy handle truyen vao,
            // nen moi con tro can mot ban sao rieng
            var copy = NativeMethods.CopyIcon(blankCursor);
            if (copy == IntPtr.Zero)
            {
                continue;
            }

            if (NativeMethods.SetSystemCursor(copy, id))
            {
                anyApplied = true;
            }
        }

        if (anyApplied)
        {
            _isHidden = true;
            AppLogger.Info("CursorHider", "Da an con tro chuot tren man hinh local");
        }
        else
        {
            AppLogger.Error("CursorHider", "Khong an duoc con tro chuot nao");
        }
    }

    public static void Restore()
    {
        if (!_isHidden)
        {
            return;
        }

        if (NativeMethods.SystemParametersInfo(NativeMethods.SPI_SETCURSORS, 0, IntPtr.Zero, 0))
        {
            _isHidden = false;
            AppLogger.Info("CursorHider", "Da khoi phuc con tro chuot");
        }
        else
        {
            var error = Marshal.GetLastWin32Error();
            AppLogger.Error("CursorHider", $"Khong khoi phuc duoc con tro, ma loi Win32: {error}");
        }
    }

    private static IntPtr CreateBlankCursor()
    {
        // AND mask = 0xFF (giu nguyen nen) va XOR mask = 0x00 (khong ve gi) => con tro trong suot
        var andMask = new byte[CursorSize * CursorSize / 8];
        var xorMask = new byte[CursorSize * CursorSize / 8];
        Array.Fill(andMask, (byte)0xFF);
        Array.Fill(xorMask, (byte)0x00);

        return NativeMethods.CreateCursor(IntPtr.Zero, 0, 0, CursorSize, CursorSize, andMask, xorMask);
    }
}
