using AnimalManagment.WPF.DTOs;
using AnimalManagment.WPF.Services;
using System.Net.Http.Json;
using System.Windows;

namespace AnimalManagment.WPF.Views
{
    public partial class UserWindow : Window
    {
        private readonly ApiService _apiService = new ApiService();

        public UserWindow()
        {
            InitializeComponent();

            WelcomeTextBlock.Text =
                $"Welcome, {UserSession.UserName}!";

            Loaded += UserWindow_Loaded;
        }

        private async void UserWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadUsersAsync();
        }

        private async Task LoadUsersAsync()
        {
            try
            {
                var response = await _apiService.Client.GetAsync(
                    "api/admin/users");

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();

                    MessageBox.Show(
                        $"Status Code: {(int)response.StatusCode}\n" +
                        $"Error: {error}");

                    return;
                }

                var users = await response.Content
                    .ReadFromJsonAsync<List<UserResponseDto>>();

                UsersDataGrid.ItemsSource = users;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading users: {ex.Message}");
            }
        }

        private void ViewAnimalsButton_Click(object sender, RoutedEventArgs e)
        {
            AnimalsWindow animalsWindow = new AnimalsWindow();
            animalsWindow.ShowDialog();
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            UserSession.Token = string.Empty;
            UserSession.UserId = string.Empty;
            UserSession.UserName = string.Empty;
            UserSession.Email = string.Empty;
            UserSession.Role = string.Empty;

            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();

            Close();
        }

        private async void RefreshUsersButton_Click(object sender, RoutedEventArgs e)
        {
            await LoadUsersAsync();
        }
    }
}