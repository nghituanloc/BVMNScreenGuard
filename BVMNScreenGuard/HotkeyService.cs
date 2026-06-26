using System.Runtime.InteropServices;

namespace BVMNScreenGuard;

internal sealed class HotkeyService : NativeWindow, IDisposable
{
    public const int HotkeyId = 1;

    private HotkeyBinding _binding = HotkeyBinding.CreateDefault();

    public event EventHandler? HotkeyPressed;

    public HotkeyBinding Binding => _binding;

    public void Register(HotkeyBinding binding)
    {
        if (!binding.IsValid())
        {
            throw new ArgumentException("Phim tat khong hop le", nameof(binding));
        }

        if (Handle == IntPtr.Zero)
        {
            CreateHandle(new CreateParams());
        }
        else
        {
            NativeMethods.UnregisterHotKey(Handle, HotkeyId);
        }

        _binding = binding;

        var success = NativeMethods.RegisterHotKey(
            Handle,
            HotkeyId,
            _binding.Modifiers,
            _binding.VirtualKey);

        if (!success)
        {
            var error = Marshal.GetLastWin32Error();
            AppLogger.Error("HotkeyService",
                $"Khong dang ky duoc phim tat {_binding.DisplayName}, ma loi Win32: {error}");
            throw new InvalidOperationException(
                $"Không đăng ký được phím tắt {_binding.DisplayName}. Có thể phím đã được ứng dụng khác dùng.");
        }

        AppLogger.Info("HotkeyService", $"Da dang ky phim tat {_binding.DisplayName}");
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == NativeMethods.WM_HOTKEY && m.WParam.ToInt32() == HotkeyId)
        {
            HotkeyPressed?.Invoke(this, EventArgs.Empty);
            return;
        }

        base.WndProc(ref m);
    }

    public void Dispose()
    {
        if (Handle != IntPtr.Zero)
        {
            NativeMethods.UnregisterHotKey(Handle, HotkeyId);
        }

        DestroyHandle();
    }
}
