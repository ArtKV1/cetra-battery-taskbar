using System.Runtime.InteropServices;
using System.Windows.Forms.VisualStyles;

namespace AsusBatteryStatusOnPanel;

class TaskbarTextForm : Form
{
    [DllImport("user32.dll")]
    static extern int GetWindowLong(IntPtr hWnd, int nIndex);
    [DllImport("user32.dll")]
    static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

    const int GWL_EXSTYLE = -20;
    const int WS_EX_TRANSPARENT = 0x20;
    const int WS_EX_TOOLWINDOW = 0x80;

    [DllImport("user32.dll", SetLastError = true)]
    static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

    static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
    const uint SWP_NOMOVE = 0x0002;
    const uint SWP_NOSIZE = 0x0001;
    const uint SWP_SHOWWINDOW = 0x0040;

    private Label lbl;
    private Action<string>? _updateTextAction;
    private int _lastWidth;
    private int _lastHeight;

    public TaskbarTextForm()
    {
        var screen = Screen.PrimaryScreen ?? Screen.AllScreens[0];

        this.FormBorderStyle = FormBorderStyle.None;
        this.StartPosition = FormStartPosition.Manual;
        this.Location = new Point(10, screen.WorkingArea.Height + ((screen.Bounds.Height - screen.WorkingArea.Height) / 4));
        this.ShowInTaskbar = false;

        this.BackColor = Color.Black;
        this.TransparencyKey = Color.Black;

        lbl = new Label();
        lbl.ForeColor = Color.White;
        lbl.Font = new Font("Trebuchet MS", 14, FontStyle.Bold);
        lbl.AutoSize = true;

        lbl.Location = new Point(0, 0);

        this.Controls.Add(lbl);

        this.Load += TaskbarTextForm_Load;

        SetWindowPos(this.Handle, HWND_TOPMOST, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_SHOWWINDOW);
    }

    private void TaskbarTextForm_Load(object? sender, EventArgs e)
    {
        IntPtr hwnd = this.Handle;
        int exStyle = GetWindowLong(hwnd, GWL_EXSTYLE);
        SetWindowLong(hwnd, GWL_EXSTYLE, exStyle | WS_EX_TRANSPARENT | WS_EX_TOOLWINDOW);
    }

    public void EnsureTopMost()
    {
        if (this.IsHandleCreated)
        {
            SetWindowPos(this.Handle, HWND_TOPMOST, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_SHOWWINDOW);
        }
    }

    public void UpdateText(string text)
    {
        if (lbl.InvokeRequired)
        {
            if (_updateTextAction == null)
            {
                _updateTextAction = UpdateTextInternal;
            }
            lbl.BeginInvoke(_updateTextAction, text);
        }
        else
        {
            UpdateTextInternal(text);
        }
    }

    private void UpdateTextInternal(string text)
    {
        lbl.Text = text;
        int newWidth = lbl.Width;
        int newHeight = lbl.Height;

        if (newWidth != _lastWidth || newHeight != _lastHeight)
        {
            this.Width = newWidth;
            this.Height = newHeight;
            _lastWidth = newWidth;
            _lastHeight = newHeight;
            
            EnsureTopMost();
        }
    }
}
