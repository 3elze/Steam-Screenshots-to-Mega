using Microsoft.Win32;
using SteamScreenshotSync.Services;
using System.IO;
using System.Windows;

namespace SteamScreenshotSync.Views;

public partial class SteamSetupWindow : Window
{
    public SteamSetupWindow()
    {
        InitializeComponent();
    }

    private void BrowseButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFolderDialog();

        if (dialog.ShowDialog() == true)
        {
            SteamPathTextBox.Text = dialog.FolderName;
            string steamExe = Path.Combine(dialog.FolderName, "steam.exe");
            string config = Path.Combine(dialog.FolderName, "config", "loginusers.vdf");

            ContinueButton.IsEnabled =
                File.Exists(steamExe) &&
                File.Exists(config);
        }
    }

    private void ContinueButton_Click(object sender, RoutedEventArgs e)
    {
        MainWindow window = new(SteamPathTextBox.Text);
        window.Show();

        Close();
    }
}