using AnimalManagment.WPF.Services;
using AnimalManagment.WPF.Views;
using System.Windows;

namespace AnimalManagment.WPF
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            WelcomeTextBlock.Text = $"Welcome, {UserSession.UserName}!";
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            UserSession.Token = string.Empty;
            UserSession.UserId = string.Empty;
            UserSession.UserName = string.Empty;
            UserSession.Email = string.Empty;

            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();

            Close();
        }
    }
}