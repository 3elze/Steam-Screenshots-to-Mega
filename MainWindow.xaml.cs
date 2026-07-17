using SteamScreenshotSync.Models;
using SteamScreenshotSync.Services;
using SteamScreenshotSync.Views;
using System.Collections.Generic;
using System.Windows;

namespace SteamScreenshotSync
{
    public partial class MainWindow : Window
    {
        private SteamAccount? _selectedSteamAccount;
        private List<SteamGame> _installedGames = new();

        public MainWindow()
        {
            InitializeComponent();
        }

        private async void SteamLogin_Click(object sender, RoutedEventArgs e)
        {
            SteamService steam = new();

            var games = steam.GetInstalledGames();

            if (games.Count == 0)
            {
                MessageBox.Show("No installed games found.");
                return;
            }

            SteamAccountPicker picker = new(steam.GetAccounts());

            picker.Owner = this;

            if (picker.ShowDialog() != true)
                return;

            SteamAccount selected = picker.SelectedAccount!;

            _selectedSteamAccount = selected;
            _installedGames = games;

            SteamStatusText.Text = "Connected";
            SteamStatusText.Foreground = System.Windows.Media.Brushes.Green;
            SteamLoginButton.Visibility = Visibility.Collapsed;
        }

        private void MegaLogin_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("MEGA connection setup next.");
        }
    }
}