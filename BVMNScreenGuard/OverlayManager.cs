using Microsoft.Win32;

namespace BVMNScreenGuard;

internal sealed class OverlayManager : IDisposable
{
    private readonly List<OverlayForm> _overlays = [];
    private bool _isVisible;

    public bool IsVisible => _isVisible;

    // Mac dinh TAT: an con tro se an ca o man hinh nguoi dieu khien (gioi han cua Windows)
    public bool HideCursor { get; set; }

    public event EventHandler? VisibilityChanged;

    public OverlayManager()
    {
        SystemEvents.DisplaySettingsChanged += OnDisplaySettingsChanged;
    }

    public void Show()
    {
        if (_isVisible)
        {
            return;
        }

        HideInternal();
        CreateOverlays();
        if (HideCursor)
        {
            CursorHider.Hide();
        }
        _isVisible = true;
        AppLogger.Info("OverlayManager", $"Da bat lop phu tren {_overlays.Count} man hinh");
        VisibilityChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Hide()
    {
        if (!_isVisible)
        {
            return;
        }

        HideInternal();
        CursorHider.Restore();
        _isVisible = false;
        AppLogger.Info("OverlayManager", "Da tat lop phu");
        VisibilityChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Toggle()
    {
        if (_isVisible)
        {
            Hide();
        }
        else
        {
            Show();
        }
    }

    public bool AnyAffinityFailed() => _overlays.Any(o => !o.AffinityApplied);

    public void ApplyCursorPreference()
    {
        if (!_isVisible)
        {
            return;
        }

        if (HideCursor)
        {
            CursorHider.Hide();
        }
        else
        {
            CursorHider.Restore();
        }
    }

    private void CreateOverlays()
    {
        foreach (var screen in Screen.AllScreens)
        {
            var overlay = new OverlayForm(screen);
            overlay.Show();
            _overlays.Add(overlay);
        }
    }

    private void HideInternal()
    {
        foreach (var overlay in _overlays)
        {
            try
            {
                overlay.Close();
                overlay.Dispose();
            }
            catch (Exception ex)
            {
                AppLogger.Error("OverlayManager", "Loi khi dong overlay", ex);
            }
        }

        _overlays.Clear();
    }

    private void OnDisplaySettingsChanged(object? sender, EventArgs e)
    {
        if (!_isVisible)
        {
            return;
        }

        AppLogger.Info("OverlayManager", "Thay doi cau hinh man hinh, tao lai lop phu");
        var wasVisible = _isVisible;
        HideInternal();
        if (wasVisible)
        {
            CreateOverlays();
        }
    }

    public void Dispose()
    {
        SystemEvents.DisplaySettingsChanged -= OnDisplaySettingsChanged;
        HideInternal();
        CursorHider.Restore();
    }
}
