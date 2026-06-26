namespace BVMNScreenGuard;

internal sealed class HotkeyConfigForm : Form
{
    private readonly Label _instructionLabel;
    private readonly Label _currentLabel;
    private readonly Button _saveButton;
    private readonly Button _cancelButton;
    private readonly Button _resetButton;
    private HotkeyBinding _selected;

    public HotkeyBinding? Result { get; private set; }

    public HotkeyConfigForm(HotkeyBinding current)
    {
        _selected = current;

        Text = "Đổi phím tắt";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(420, 200);
        KeyPreview = true;

        _instructionLabel = new Label
        {
            Text = "Nhấn tổ hợp phím mới (cần có Ctrl, Alt, Shift hoặc Win):",
            AutoSize = false,
            Bounds = new Rectangle(16, 16, 388, 40)
        };

        _currentLabel = new Label
        {
            Text = $"Phím hiện tại: {current.DisplayName}",
            AutoSize = false,
            Bounds = new Rectangle(16, 60, 388, 30),
            Font = new Font(Font.FontFamily, 11F, FontStyle.Bold)
        };

        _resetButton = new Button
        {
            Text = "Mặc định",
            Bounds = new Rectangle(16, 110, 90, 32)
        };
        _resetButton.Click += (_, _) =>
        {
            _selected = HotkeyBinding.CreateDefault();
            _currentLabel.Text = $"Phím đã chọn: {_selected.DisplayName}";
        };

        _cancelButton = new Button
        {
            Text = "Hủy",
            Bounds = new Rectangle(220, 110, 90, 32),
            DialogResult = DialogResult.Cancel
        };

        _saveButton = new Button
        {
            Text = "Lưu",
            Bounds = new Rectangle(320, 110, 84, 32)
        };
        _saveButton.Click += (_, _) => SaveAndClose();

        Controls.Add(_instructionLabel);
        Controls.Add(_currentLabel);
        Controls.Add(_resetButton);
        Controls.Add(_cancelButton);
        Controls.Add(_saveButton);

        CancelButton = _cancelButton;
        KeyDown += OnFormKeyDown;
    }

    private void OnFormKeyDown(object? sender, KeyEventArgs e)
    {
        e.SuppressKeyPress = true;

        if (HotkeyBinding.IsModifierKey(e.KeyCode))
        {
            return;
        }

        var binding = HotkeyBinding.FromKeyEvent(e);
        if (!binding.IsValid())
        {
            _currentLabel.Text = "Cần giữ thêm Ctrl, Alt, Shift hoặc Win";
            return;
        }

        _selected = binding;
        _currentLabel.Text = $"Phím đã chọn: {_selected.DisplayName}";
    }

    private void SaveAndClose()
    {
        if (!_selected.IsValid())
        {
            MessageBox.Show(
                "Phím tắt không hợp lệ. Hãy chọn tổ hợp có Ctrl, Alt, Shift hoặc Win.",
                "BVMN Screen Guard",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        Result = _selected;
        DialogResult = DialogResult.OK;
        Close();
    }
}
