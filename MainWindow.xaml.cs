using SteamScreenshotSync.Models;
using SteamScreenshotSync.Services;
using SteamScreenshotSync.Views;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;

namespace SteamScreenshotSync
{
    public partial class MainWindow : Window
    {
        private SteamAccount? _selectedSteamAccount;
        private List<SteamScreenshotCollection> _collections = new();
        private bool _steamConnected = false;
        private bool _megaConnected = false;
        private MegaService? _megaService;
        private readonly string _steamPath;
        private string _megaEmail = "";
        private readonly SettingsService _settings = new();


        public MainWindow(string steamPath)
        {
            InitializeComponent();

            _steamPath = steamPath;
        }

        private async void SteamLogin_Click(object sender, RoutedEventArgs e)
        {
            SteamService steam = new();
            //steam.GetAccounts(_steamPath);

            SteamAccountPicker picker = new(steam.GetAccounts(_steamPath));

            picker.Owner = this;

            if (picker.ShowDialog() != true)
                return;

            SteamAccount selected = picker.SelectedAccount!;

            MessageBox.Show(
    $"Persona: {selected.PersonaName}\n" +
    $"Account: {selected.AccountName}");

            var collections = await steam.GetScreenshotCollections(
    _steamPath,
    selected.AccountId);

            if (collections.Count == 0)
            {
                MessageBox.Show("No screenshot collections found.");
                return;
            }

            _selectedSteamAccount = selected;
            _collections = collections;

            _steamConnected = true;

            TryOpenDashboard();

            SteamStatusText.Text = "Connected";
            SteamStatusText.Foreground = System.Windows.Media.Brushes.Green;
            SteamLoginButton.Visibility = Visibility.Collapsed;
        }

        private void TryOpenDashboard()
        {
            if (!_steamConnected || !_megaConnected)
                return;

            MainDashboard dashboard = new(
    _collections,
    _megaService!,
    _selectedSteamAccount!,
    _steamPath,
    _megaEmail);
            dashboard.Show();

            Close();
        }

        private async void MegaLogin_Click(object sender, RoutedEventArgs e)
        {
            MegaLoginWindow login = new()
            {
                Owner = this
            };

            if (login.ShowDialog() != true)
                return;

            _megaService = new MegaService();

            try
            {
                await _megaService.LoginAsync(login.Email, login.Password);

                _megaConnected = true;
                _megaEmail = login.Email;

                MegaStatusText.Text = "Connected";
                MegaStatusText.Foreground = System.Windows.Media.Brushes.Green;
                MegaLoginButton.Visibility = Visibility.Collapsed;

                TryOpenDashboard();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "MEGA Login Failed",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}