using System;
using System.Drawing;
using System.Windows.Forms;

namespace DesktopApp;

public sealed class MainForm : Form
{
    private readonly NotifyIcon _notifyIcon;
    private readonly Button _btnNotifier;

    public MainForm()
    {
        Text = "Desktop App - Notification Balloon";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(420, 180);

        _btnNotifier = new Button
        {
            Text = "Afficher notification",
            AutoSize = true,
            Location = new Point(20, 20)
        };
        _btnNotifier.Click += BtnNotifier_Click;
        Controls.Add(_btnNotifier);

        _notifyIcon = new NotifyIcon
        {
            Icon = SystemIcons.Information,
            Text = "App de test",
            Visible = true
        };

        var menu = new ContextMenuStrip();
        menu.Items.Add("Ouvrir", null, (_, _) => RestoreFromTray());
        menu.Items.Add("Quitter", null, (_, _) => Close());
        _notifyIcon.ContextMenuStrip = menu;

        _notifyIcon.DoubleClick += (_, _) => RestoreFromTray();
        Resize += MainForm_Resize;
    }

    private void BtnNotifier_Click(object? sender, EventArgs e)
    {
        ShowNotification("Notification", "Traitement terminé avec succès.", ToolTipIcon.Info);
    }

    private void MainForm_Resize(object? sender, EventArgs e)
    {
        if (WindowState == FormWindowState.Minimized)
        {
            Hide();
            ShowNotification("Application réduite", "L'application continue dans la zone de notification.", ToolTipIcon.Info);
        }
    }

    private void RestoreFromTray()
    {
        Show();
        WindowState = FormWindowState.Normal;
        Activate();
    }

    private void ShowNotification(string title, string message, ToolTipIcon icon)
    {
        _notifyIcon.BalloonTipTitle = title;
        _notifyIcon.BalloonTipText = message;
        _notifyIcon.BalloonTipIcon = icon;
        _notifyIcon.ShowBalloonTip(3000);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        _notifyIcon.Visible = false;
        _notifyIcon.Dispose();
        base.OnFormClosing(e);
    }
}
