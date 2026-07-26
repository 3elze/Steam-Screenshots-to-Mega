using SteamScreenshotSync.Models;
using SteamScreenshotSync.Services;
using System.Collections.Generic;
using System.Windows;
using System.Linq;
using System;
using System.Windows.Media.Imaging;


namespace SteamScreenshotSync.Views
{
    public partial class MainDashboard : Window
    {
        private readonly List<SteamScreenshotCollection> _collections;
        private readonly MegaService _megaService;
        private readonly SettingsService _settings = new();

        public MainDashboard(
    List<SteamScreenshotCollection> collections,
    MegaService megaService,
    SteamAccount account,
    string steamPath,
    string megaEmail)
        {
            InitializeComponent();

            _collections = collections;
            _megaService = megaService;

            GamesList.ItemsSource = _collections;
            var savedGames = _settings.Load();

            foreach (var collection in _collections)
            {
                var saved = savedGames.FirstOrDefault(g => g.AppId == collection.AppId);

                if (saved != null)
                    collection.MegaFolder = saved.MegaFolder;
            }

            UsernameText.Text = account.PersonaName;
            MegaEmailText.Text = megaEmail;
            SteamPathText.Text = steamPath;

            if (!string.IsNullOrWhiteSpace(account.AvatarUrl))
            {
                AvatarImage.Source = new BitmapImage(new Uri(account.AvatarUrl));
            }
        }
    }
}