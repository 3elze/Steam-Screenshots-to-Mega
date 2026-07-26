using SteamScreenshotSync.Models;
using SteamScreenshotSync.Services;
using System.Collections.Generic;
using System.Windows;

namespace SteamScreenshotSync.Views
{
    public partial class SteamAccountPicker : Window
    {
        public SteamAccount? SelectedAccount { get; private set; }

        public SteamAccountPicker(List<SteamAccount> accounts)
        {
            InitializeComponent();

            AccountsList.ItemsSource = accounts;
            AccountsList.SelectedIndex = -1;

            Loaded += async (_, _) =>
            {
                SteamService steam = new();

                await steam.FillAvatarsAsync(accounts);

                AccountsList.Items.Refresh();
            };
        }

        private void ContinueButton_Click(object sender, RoutedEventArgs e)
        {
            if (AccountsList.SelectedItem is not SteamAccount account)
            {
                MessageBox.Show("Please select an account.");
                return;
            }

            SelectedAccount = account;

            DialogResult = true;
            Close();
        }
    }
}