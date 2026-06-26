using System.Runtime.InteropServices;

namespace BVMNScreenGuard;

internal sealed class OverlayForm : Form
{
    private readonly Label _messageLabel;
    public bool AffinityApplied { get; private set; }

    public OverlayForm(Screen screen)
    {
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        Bounds = screen.Bounds;
        TopMost = true;
        ShowInTaskbar = false;
        BackColor = Color.Black;
        Opacity = 1.0;
        KeyPreview = true;

        _messageLabel = new Label
        {
            // Text = "Màn hình đang được bảo vệ",
            Text = " ",
            ForeColor = Color.FromArgb(180, 180, 180),
            BackColor = Color.Black,
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleCenter,
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point)
        };

        Controls.Add(_messageLabel);
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);

        // Cua so layered can dat alpha thu cong (255 = duc hoan toan) de hien thi mau den,
        // vi khong dung Form.Opacity. Neu khong dat, cua so layered se vo hinh.
        if (!NativeMethods.SetLayeredWindowAttributes(Handle, 0, 255, NativeMethods.LWA_ALPHA))
        {
            var error = Marshal.GetLastWin32Error();
            AppLogger.Error("OverlayForm", $"SetLayeredWindowAttributes that bai, ma loi Win32: {error}");
        }

        ApplyDisplayAffinity();
        BringToFront();
        NativeMethods.SetWindowPos(Handle, NativeMethods.HWND_TOPMOST, 0, 0, 0, 0, 0x0001 | 0x0002);
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        ApplyDisplayAffinity();
    }

    private void ApplyDisplayAffinity()
    {
        if (AffinityApplied || !IsHandleCreated)
        {
            return;
        }

        var success = NativeMethods.SetWindowDisplayAffinity(Handle, NativeMethods.WDA_EXCLUDEFROMCAPTURE);
        if (success)
        {
            AffinityApplied = true;
            AppLogger.Info("OverlayForm", $"Da ap dung WDA_EXCLUDEFROMCAPTURE tren man hinh {Bounds}");
        }
        else
        {
            var error = Marshal.GetLastWin32Error();
            AppLogger.Error("OverlayForm", $"SetWindowDisplayAffinity that bai, ma loi Win32: {error}");
        }
    }

    protected override CreateParams CreateParams
    {
        get
        {
            // WS_EX_NOACTIVATE: khong chiem focus ban phim
            // WS_EX_LAYERED + WS_EX_TRANSPARENT: cho chuot xuyen qua xuong desktop ben duoi
            // de nguoi remote van dieu khien duoc, lop phu chi che hien thi
            var cp = base.CreateParams;
            cp.ExStyle |= NativeMethods.WS_EX_NOACTIVATE
                          | NativeMethods.WS_EX_LAYERED
                          | NativeMethods.WS_EX_TRANSPARENT;
            return cp;
        }
    }
}
