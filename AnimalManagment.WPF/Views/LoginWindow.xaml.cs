using AnimalManagment.WPF.DTOs;
using AnimalManagment.WPF.Services;
using System.Net.Http;
using System.Windows;

namespace AnimalManagment.WPF.Views
{
    public partial class LoginWindow : Window
    {
        private readonly AuthService _authService;

        public LoginWindow()
        {
            InitializeComponent();
            _authService = new AuthService();
        }

       
        private async void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string email = EmailTextBox.Text.Trim();
            string password = PasswordBox.Password;

            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter email and password.");
                return;
            }

            LoginButton.IsEnabled = false;
            LoginProgressBar.Visibility = Visibility.Visible;

            var dto = new LoginRequestDto
            {
                Email = email,
                Password = password
            };

            try
            {
                var result = await _authService.LoginAsync(dto);

                if (result == null)
                {
                    UserSession.Token = string.Empty;
                    UserSession.UserId = string.Empty;
                    UserSession.UserName = string.Empty;
                    UserSession.Email = string.Empty;
                    UserSession.Role = string.Empty;

                    MessageBox.Show(
                        "Invalid email or password.",
                        "Login Failed",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);

                    return;
                }

                UserSession.Token = result.Token;
                UserSession.UserId = result.UserId;
                UserSession.UserName = result.UserName;
                UserSession.Email = result.Email;
                UserSession.Role = result.Role;

                await Task.Delay(2000);

                if (UserSession.Role == "Admin")
                {
                    AdminWindow adminWindow = new AdminWindow();
                    adminWindow.Show();
                }
                else if (UserSession.Role == "User")
                {
                    UserWindow userWindow = new UserWindow();
                    userWindow.Show();
                }
                else
                {
                    throw new InvalidOperationException("Unknown user role.");
                }

                Close();
            }
            catch (HttpRequestException)
            {
                MessageBox.Show(
                    "Cannot connect to the server. Please try again later.",
                    "Connection Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "An unexpected error occurred. Please try again.",
                    "Login Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            finally
            {
                LoginButton.IsEnabled = true;
                LoginProgressBar.Visibility = Visibility.Collapsed;
            }
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            RegisterWindow registerWindow = new RegisterWindow();
            registerWindow.Show();

            Close();
        }
    }
}