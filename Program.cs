using System.Runtime.InteropServices;
using System.Text.Json;

namespace ScreenLamp;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        

        


        ApplicationConfiguration.Initialize();
        try
        {
            Application.Run(new LampForm());
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.ToString(), "ScreenLamp error");
        }
    }
}

internal sealed class LampSettings
{
    public int Height { get; set; } = 40;
    public int Brightness { get; set; } = 100;
    public int Warmth { get; set; } = 0;
}

internal sealed class LampForm : Form
{
    private const int WM_HOTKEY = 0x0312;
    private const uint MOD_ALT = 0x0001;
    private const uint MOD_CONTROL = 0x0002;
    private const uint MOD_NOREPEAT = 0x4000;

    private readonly NotifyIcon tray;
    private readonly ContextMenuStrip menu;
    private readonly LampSettings settings;
    private readonly string settingsPath;

    private bool enabled = true;

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool RegisterHotKey(
        IntPtr hWnd, int id, uint modifiers, uint key);

    [DllImport("user32.dll")]
    private static extern bool UnregisterHotKey(
        IntPtr hWnd, int id);

    public LampForm()
    {
        settingsPath = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "ScreenLamp",
            "settings.json");

        settings = LoadSettings();

        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        ShowInTaskbar = false;
        TopMost = true;
        AutoScaleMode = AutoScaleMode.None;

        menu = new ContextMenuStrip();

        tray = new NotifyIcon
        {
            Icon = SystemIcons.Information,
            Text = "ScreenLamp",
            ContextMenuStrip = menu,
            Visible = true
        };

        tray.DoubleClick += (_, _) => ToggleLamp();

        ApplySettings();
        UpdateMenu();
    }

    protected override bool ShowWithoutActivation => true;

    protected override CreateParams CreateParams
    {
        get
        {
            var cp = base.CreateParams;

            
            
            
            cp.ExStyle |= 0x00000080;

            return cp;
        }
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);

        uint modifiers = MOD_CONTROL | MOD_ALT | MOD_NOREPEAT;

        bool success = RegisterHotKey(Handle, 1, modifiers, (uint)Keys.L);
        success &= RegisterHotKey(Handle, 2, modifiers, (uint)Keys.Up);
        success &= RegisterHotKey(Handle, 3, modifiers, (uint)Keys.Down);
        success &= RegisterHotKey(Handle, 4, modifiers, (uint)Keys.Right);
        success &= RegisterHotKey(Handle, 5, modifiers, (uint)Keys.Left);

        if (!success)
        {
            MessageBox.Show(
                "Some hotkeys are already in use. Use the tray menu.",
                "ScreenLamp",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    protected override void OnHandleDestroyed(EventArgs e)
    {
        for (int i = 1; i <= 5; i++)
            UnregisterHotKey(Handle, i);

        base.OnHandleDestroyed(e);
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == WM_HOTKEY)
        {
            switch (m.WParam.ToInt32())
            {
                case 1: ToggleLamp(); break;
                case 2: ChangeHeight(5); break;
                case 3: ChangeHeight(-5); break;
                case 4: ChangeBrightness(5); break;
                case 5: ChangeBrightness(-5); break;
            }
        }

        base.WndProc(ref m);
    }

    private void ToggleLamp()
    {
        enabled = !enabled;
        Visible = enabled;
        UpdateMenu();
    }

    private void ChangeHeight(int delta)
    {
        settings.Height = Math.Clamp(settings.Height + delta, 5, 90);
        ApplySettings();
        SaveSettings();
        UpdateMenu();
    }

    private void ChangeBrightness(int delta)
    {
        settings.Brightness = Math.Clamp(
            settings.Brightness + delta, 10, 100);

        ApplySettings();
        SaveSettings();
        UpdateMenu();
    }

    private void SetWarmth(int value)
    {
        settings.Warmth = value;
        ApplySettings();
        SaveSettings();
        UpdateMenu();
    }

    private void ApplySettings()
    {
        var screen = Screen.PrimaryScreen!.Bounds;

        Bounds = new Rectangle(
            screen.X,
            screen.Y,
            screen.Width,
            screen.Height * settings.Height / 100);

        double brightness = settings.Brightness / 100.0;
        double warmth = settings.Warmth / 100.0;

        BackColor = Color.FromArgb(
            (int)(255 * brightness),
            (int)((255 - 45 * warmth) * brightness),
            (int)((255 - 110 * warmth) * brightness));
    }

    private void UpdateMenu()
    {
        menu.Items.Clear();

        menu.Items.Add(
            enabled ? "Turn off" : "Turn on",
            null,
            (_, _) => ToggleLamp());

        menu.Items.Add(new ToolStripSeparator());

        var height = new ToolStripMenuItem(
            $"Height: {settings.Height}%");

        foreach (int value in new[] { 10, 20, 30, 40, 50, 60, 70, 80 })
        {
            var item = new ToolStripMenuItem($"{value}%")
            {
                Checked = settings.Height == value
            };

            item.Click += (_, _) =>
                ChangeHeight(value - settings.Height);

            height.DropDownItems.Add(item);
        }

        menu.Items.Add(height);

        var brightness = new ToolStripMenuItem(
            $"Brightness: {settings.Brightness}%");

        foreach (int value in new[] { 25, 50, 75, 90, 100 })
        {
            var item = new ToolStripMenuItem($"{value}%")
            {
                Checked = settings.Brightness == value
            };

            item.Click += (_, _) =>
                ChangeBrightness(value - settings.Brightness);

            brightness.DropDownItems.Add(item);
        }

        menu.Items.Add(brightness);

        var temperature = new ToolStripMenuItem("Temperature");

        foreach (var option in new[]
        {
            (Name: "Pure white", Value: 0),
            (Name: "Neutral warm", Value: 30),
            (Name: "Warm", Value: 60),
            (Name: "Very warm", Value: 100)
        })
        {
            var item = new ToolStripMenuItem(option.Name)
            {
                Checked = settings.Warmth == option.Value
            };

            item.Click += (_, _) => SetWarmth(option.Value);

            temperature.DropDownItems.Add(item);
        }

        menu.Items.Add(temperature);
        menu.Items.Add(new ToolStripSeparator());

        menu.Items.Add("Exit", null, (_, _) => Close());
    }

    private LampSettings LoadSettings()
    {
        try
        {
            var result = JsonSerializer.Deserialize<LampSettings>(
                File.ReadAllText(settingsPath)) ?? new LampSettings();

            result.Height = Math.Clamp(result.Height, 5, 90);
            result.Brightness = Math.Clamp(result.Brightness, 10, 100);
            result.Warmth = Math.Clamp(result.Warmth, 0, 100);

            return result;
        }
        catch
        {
            return new LampSettings();
        }
    }

    private void SaveSettings()
    {
        Directory.CreateDirectory(
            Path.GetDirectoryName(settingsPath)!);

        File.WriteAllText(
            settingsPath,
            JsonSerializer.Serialize(settings));
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        tray.Visible = false;
        tray.Dispose();
        menu.Dispose();

        base.OnFormClosed(e);
    }
}


