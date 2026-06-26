using System.Text.Json.Serialization;

namespace BVMNScreenGuard;

internal sealed class HotkeyBinding
{
    // Mac dinh: Ctrl+Alt+P (P = bao ve)
    public const uint DefaultModifiers = NativeMethods.MOD_CONTROL | NativeMethods.MOD_ALT;
    public const uint DefaultVirtualKey = 0x50; // P

    public uint Modifiers { get; set; } = DefaultModifiers;
    public uint VirtualKey { get; set; } = DefaultVirtualKey;

    [JsonIgnore]
    public string DisplayName => FormatDisplayName(Modifiers, VirtualKey);

    public static HotkeyBinding CreateDefault() => new();

    public bool IsValid()
    {
        if (VirtualKey == 0)
        {
            return false;
        }

        // Can it nhat mot phim dieu khien de tranh kich hoat nham
        var hasModifier = (Modifiers & (NativeMethods.MOD_CONTROL | NativeMethods.MOD_SHIFT
            | NativeMethods.MOD_ALT | NativeMethods.MOD_WIN)) != 0;
        return hasModifier;
    }

    public static HotkeyBinding FromKeyEvent(KeyEventArgs e)
    {
        uint modifiers = 0;
        if (e.Control)
        {
            modifiers |= NativeMethods.MOD_CONTROL;
        }

        if (e.Shift)
        {
            modifiers |= NativeMethods.MOD_SHIFT;
        }

        if (e.Alt)
        {
            modifiers |= NativeMethods.MOD_ALT;
        }

        var modifierKeys = Control.ModifierKeys;
        if ((modifierKeys & Keys.LWin) != 0 || (modifierKeys & Keys.RWin) != 0)
        {
            modifiers |= NativeMethods.MOD_WIN;
        }

        return new HotkeyBinding
        {
            Modifiers = modifiers,
            VirtualKey = (uint)e.KeyCode
        };
    }

    public static bool IsModifierKey(Keys key) =>
        key is Keys.ControlKey or Keys.LControlKey or Keys.RControlKey
            or Keys.ShiftKey or Keys.LShiftKey or Keys.RShiftKey
            or Keys.Menu or Keys.LMenu or Keys.RMenu
            or Keys.LWin or Keys.RWin;

    private static string FormatDisplayName(uint modifiers, uint virtualKey)
    {
        var parts = new List<string>();
        if ((modifiers & NativeMethods.MOD_CONTROL) != 0)
        {
            parts.Add("Ctrl");
        }

        if ((modifiers & NativeMethods.MOD_SHIFT) != 0)
        {
            parts.Add("Shift");
        }

        if ((modifiers & NativeMethods.MOD_ALT) != 0)
        {
            parts.Add("Alt");
        }

        if ((modifiers & NativeMethods.MOD_WIN) != 0)
        {
            parts.Add("Win");
        }

        var keyName = ((Keys)virtualKey).ToString();
        parts.Add(keyName);
        return string.Join("+", parts);
    }
}
