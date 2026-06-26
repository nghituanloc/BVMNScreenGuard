using System.Runtime.InteropServices;

namespace BVMNScreenGuard;

internal static class RemoteSessionDetector
{
    private static readonly string[] HostProcessNames =
    [
        "teamviewer",
        "teamviewer_service",
        "tv_w32",
        "tv_x64",
        "ultravnc",
        "uvnc",
        "winvnc",
        "vncserver",
        "anydesk",
        "parsec",
        "rustdesk"
    ];

    public static bool IsRemoteSessionActive()
    {
        if (IsRdpClientSession())
        {
            AppLogger.Info("RemoteSessionDetector", "Phat hien phien RDP (client)");
            return true;
        }

        if (HasIncomingRdpSession())
        {
            AppLogger.Info("RemoteSessionDetector", "Phat hien phien RDP dang ket noi vao may");
            return true;
        }

        if (HasHostProcessRunning())
        {
            AppLogger.Info("RemoteSessionDetector", "Phat hien phan mem remote dang chay");
            return true;
        }

        return false;
    }

    private static bool IsRdpClientSession()
    {
        try
        {
            return NativeMethods.GetSystemMetrics(NativeMethods.SM_REMOTESESSION) != 0;
        }
        catch (Exception ex)
        {
            AppLogger.Error("RemoteSessionDetector", "Loi khi kiem tra RDP", ex);
            return false;
        }
    }

    private static bool HasIncomingRdpSession()
    {
        IntPtr sessionInfoPtr = IntPtr.Zero;
        try
        {
            if (!NativeMethods.WTSEnumerateSessions(
                    NativeMethods.WTS_CURRENT_SERVER_HANDLE,
                    0,
                    1,
                    out sessionInfoPtr,
                    out var count))
            {
                return false;
            }

            var currentSessionId = System.Diagnostics.Process.GetCurrentProcess().SessionId;
            var structSize = Marshal.SizeOf<NativeMethods.WtsSessionInfo>();

            for (var i = 0; i < count; i++)
            {
                var data = Marshal.PtrToStructure<NativeMethods.WtsSessionInfo>(
                    IntPtr.Add(sessionInfoPtr, i * structSize));

                if (data.State != NativeMethods.WtsConnectState.Active || data.SessionId == currentSessionId)
                {
                    continue;
                }

                var stationName = Marshal.PtrToStringAuto(data.PWinStationName) ?? string.Empty;
                if (stationName.StartsWith("RDP", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
        }
        catch (Exception ex)
        {
            AppLogger.Error("RemoteSessionDetector", "Loi khi kiem tra phien RDP host", ex);
        }
        finally
        {
            if (sessionInfoPtr != IntPtr.Zero)
            {
                NativeMethods.WTSFreeMemory(sessionInfoPtr);
            }
        }

        return false;
    }

    private static bool HasHostProcessRunning()
    {
        try
        {
            var running = System.Diagnostics.Process.GetProcesses();
            foreach (var process in running)
            {
                try
                {
                    var name = process.ProcessName.ToLowerInvariant();
                    if (HostProcessNames.Any(h => name.Contains(h, StringComparison.Ordinal)))
                    {
                        return true;
                    }
                }
                catch
                {
                    // Bo qua process khong truy cap duoc
                }
                finally
                {
                    process.Dispose();
                }
            }
        }
        catch (Exception ex)
        {
            AppLogger.Error("RemoteSessionDetector", "Loi khi quet process remote", ex);
        }

        return false;
    }
}
