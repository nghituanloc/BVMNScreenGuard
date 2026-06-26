namespace BVMNScreenGuard;

internal sealed class AppTrayContext : ApplicationContext
{
    private readonly NotifyIcon _trayIcon;
    private readonly OverlayManager _overlayManager;
    private readonly HotkeyService _hotkeyService;
    private readonly ToolStripMenuItem _toggleMenuItem;
    private readonly ToolStripMenuItem _hideCursorMenuItem;
    private readonly ToolStripMenuItem _hotkeyInfoMenuItem;
    private readonly ToolStripMenuItem _startWithWindowsMenuItem;

    public AppTrayContext()
    {
        _overlayManager = new OverlayManager();
        _overlayManager.VisibilityChanged += (_, _) => UpdateMenuState();

        _toggleMenuItem = new ToolStripMenuItem("Bật lớp phủ", null, (_, _) => ToggleOverlay());

        _hideCursorMenuItem = new ToolStripMenuItem("Ẩn con trỏ chuột", null, (_, _) => ToggleHideCursor())
        {
            CheckOnClick = true,
            Checked = _overlayManager.HideCursor,
            ToolTipText = "Ẩn con trỏ ở máy này. Lưu ý: người điều khiển từ xa cũng sẽ không thấy con trỏ."
        };

        _hotkeyInfoMenuItem = new ToolStripMenuItem { Enabled = false };
        var changeHotkeyItem = new ToolStripMenuItem("Đổi phím tắt...", null, (_, _) => ChangeHotkey());

        _startWithWindowsMenuItem = new ToolStripMenuItem("Chạy cùng Windows", null, (_, _) => ToggleStartWithWindows())
        {
            CheckOnClick = true,
            Checked = StartupManager.IsEnabled()
        };

        var exitItem = new ToolStripMenuItem("Thoát", null, (_, _) => ExitApplication());

        var menu = new ContextMenuStrip();
        menu.Items.Add(_toggleMenuItem);
        menu.Items.Add(_hideCursorMenuItem);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(_hotkeyInfoMenuItem);
        menu.Items.Add(changeHotkeyItem);
        menu.Items.Add(_startWithWindowsMenuItem);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(exitItem);

        _trayIcon = new NotifyIcon
        {
            Text = "BVMN Screen Guard",
            Icon = SystemIcons.Shield,
            Visible = true,
            ContextMenuStrip = menu
        };
        _trayIcon.DoubleClick += (_, _) => ToggleOverlay();

        _hotkeyService = new HotkeyService();
        _hotkeyService.HotkeyPressed += (_, _) => ToggleOverlay();

        try
        {
            var hotkey = AppSettings.LoadHotkey();
            _hotkeyService.Register(hotkey);
            UpdateHotkeyMenuLabel();
        }
        catch (Exception ex)
        {
            AppLogger.Error("AppTrayContext", "Khong khoi tao duoc phim tat", ex);
            _trayIcon.ShowBalloonTip(
                5000,
                "BVMN Screen Guard",
                "Không đăng ký được phím tắt. Dùng menu khay hệ thống để bật/tắt hoặc đổi phím khác.",
                ToolTipIcon.Warning);
        }

        AppLogger.Info("AppTrayContext", "Ung dung da khoi dong");
        _trayIcon.ShowBalloonTip(
            3000,
            "BVMN Screen Guard",
            $"Ứng dụng đang chạy nền. Nhấn {_hotkeyService.Binding.DisplayName} để bật/tắt lớp phủ.",
            ToolTipIcon.Info);
    }

    private void ChangeHotkey()
    {
        using var form = new HotkeyConfigForm(_hotkeyService.Binding);
        if (form.ShowDialog() != DialogResult.OK || form.Result is not { } newHotkey)
        {
            return;
        }

        try
        {
            _hotkeyService.Register(newHotkey);
            AppSettings.SaveHotkey(newHotkey);
            UpdateHotkeyMenuLabel();
            _trayIcon.ShowBalloonTip(
                3000,
                "BVMN Screen Guard",
                $"Đã đổi phím tắt thành {newHotkey.DisplayName}.",
                ToolTipIcon.Info);
        }
        catch (Exception ex)
        {
            AppLogger.Error("AppTrayContext", "Khong doi duoc phim tat", ex);
            MessageBox.Show(
                ex.Message,
                "BVMN Screen Guard",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    private void UpdateHotkeyMenuLabel()
    {
        _hotkeyInfoMenuItem.Text = $"Phím tắt: {_hotkeyService.Binding.DisplayName}";
    }

    private void ToggleOverlay()
    {
        _overlayManager.Toggle();

        if (_overlayManager.IsVisible)
        {
            if (!RemoteSessionDetector.IsRemoteSessionActive())
            {
                _trayIcon.ShowBalloonTip(
                    5000,
                    "BVMN Screen Guard",
                    "Chưa phát hiện phiên remote — lớp phủ vẫn che màn hình local của bạn.",
                    ToolTipIcon.Warning);
            }

            if (_overlayManager.AnyAffinityFailed())
            {
                _trayIcon.ShowBalloonTip(
                    5000,
                    "BVMN Screen Guard",
                    "Không áp dụng được chế độ loại khỏi capture. Remote có thể vẫn thấy lớp phủ.",
                    ToolTipIcon.Warning);
            }
            else
            {
                _trayIcon.ShowBalloonTip(
                    3000,
                    "BVMN Screen Guard",
                    "Đã bật bảo vệ màn hình.",
                    ToolTipIcon.Info);
            }
        }
        else
        {
            _trayIcon.ShowBalloonTip(
                3000,
                "BVMN Screen Guard",
                "Đã tắt bảo vệ màn hình.",
                ToolTipIcon.Info);
        }

        UpdateMenuState();
    }

    private void ToggleHideCursor()
    {
        _overlayManager.HideCursor = _hideCursorMenuItem.Checked;
        _overlayManager.ApplyCursorPreference();
        AppLogger.Info("AppTrayContext", $"Tuy chon an con tro: {_overlayManager.HideCursor}");

        if (_overlayManager.HideCursor)
        {
            _trayIcon.ShowBalloonTip(
                4000,
                "BVMN Screen Guard",
                "Đã bật ẩn con trỏ. Người điều khiển từ xa cũng sẽ không thấy con trỏ.",
                ToolTipIcon.Warning);
        }
    }

    private void ToggleStartWithWindows()
    {
        var enabled = _startWithWindowsMenuItem.Checked;
        try
        {
            StartupManager.SetEnabled(enabled);
            AppSettings.SaveStartWithWindows(enabled);
            _trayIcon.ShowBalloonTip(
                3000,
                "BVMN Screen Guard",
                enabled ? "Đã bật chạy cùng Windows." : "Đã tắt chạy cùng Windows.",
                ToolTipIcon.Info);
        }
        catch (Exception ex)
        {
            AppLogger.Error("AppTrayContext", "Khong cap nhat duoc khoi dong cung Windows", ex);
            _startWithWindowsMenuItem.Checked = StartupManager.IsEnabled();
            MessageBox.Show(
                "Không cập nhật được cài đặt khởi động. Thử chạy ứng dụng với quyền người dùng bình thường.",
                "BVMN Screen Guard",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    private void UpdateMenuState()
    {
        _toggleMenuItem.Text = _overlayManager.IsVisible ? "Tắt lớp phủ" : "Bật lớp phủ";
    }

    private void ExitApplication()
    {
        AppLogger.Info("AppTrayContext", "Nguoi dung thoat ung dung");
        _overlayManager.Hide();
        _trayIcon.Visible = false;
        _hotkeyService.Dispose();
        _overlayManager.Dispose();
        _trayIcon.Dispose();
        ExitThread();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _hotkeyService.Dispose();
            _overlayManager.Dispose();
            _trayIcon.Dispose();
        }

        base.Dispose(disposing);
    }
}
