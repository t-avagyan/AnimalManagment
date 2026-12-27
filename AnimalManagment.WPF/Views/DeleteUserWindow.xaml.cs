using AnimalManagment.WPF.DTOs;
using AnimalManagment.WPF.Services;
using System.Net.Http.Json;
using System.Windows;

namespace AnimalManagment.WPF.Views
{
    public partial class DeleteUserWindow : Window
    {
        private readonly ApiService _apiService = new ApiService();

        public DeleteUserWindow()
        {
            InitializeComponent();
            Loaded += DeleteUserWindow_Loaded;
        }

        private async void DeleteUserWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadUsersAsync();
        }

        private async Task LoadUsersAsync()
        {
            var response = await _apiService.Client.GetAsync("api/admin/users");

            if (!response.IsSuccessStatusCode)
            {
                MessageBox.Show("Failed to load users.");
                return;
            }

            var users = await response.Content.ReadFromJsonAsync<List<UserResponseDto>>();

            UsersComboBox.ItemsSource = users;
        }

        private async void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (UsersComboBox.SelectedValue == null)
            {
                MessageBox.Show("Please select a user.");
                return;
            }

            string userId = UsersComboBox.SelectedValue.ToString()!;

            var result = MessageBox.Show(
                "Are you sure you want to delete this user?",
                "Confirm Delete",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes)
                return;

            var response = await _apiService.Client.DeleteAsync(
                $"api/admin/users/{userId}");

            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show("User deleted successfully!");
                DialogResult = true;
                Close();
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                MessageBox.Show(error, "Delete Failed");
            }
        }
    }
}