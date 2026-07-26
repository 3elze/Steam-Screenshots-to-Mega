using System.Windows;

namespace SteamScreenshotSync.Views;

public partial class MegaLoginWindow : Window
{
    public string Email => EmailBox.Text;

    public string Password => PasswordBox.Password;

    public MegaLoginWindow()
    {
        InitializeComponent();
    }

    private void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(Email) ||
            string.IsNullOrWhiteSpace(Password))
        {
            MessageBox.Show("Enter your email and password.");
            return;
        }

        DialogResult = true;
        Close();
    }
}