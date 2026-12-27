using AnimalManagment.Application.DTOs;
using AnimalManagment.WPF.Services;
using System.Net.Http.Json;
using System.Windows;

namespace AnimalManagment.WPF.Views
{
    public partial class UpdateUserWindow : Window
    {
        private readonly ApiService _apiService = new ApiService();

        public UpdateUserWindow()
        {
            InitializeComponent();
            Loaded += UpdateUserWindow_Loaded;
        }

        private async void UpdateUserWindow_Loaded(object sender, RoutedEventArgs e)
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

        private async void LoadUserButton_Click(object sender, RoutedEventArgs e)
        {
            if (UsersComboBox.SelectedValue == null)
            {
                MessageBox.Show("Please select a user.");
                return;
            }

            string userId = UsersComboBox.SelectedValue.ToString()!;

            var response = await _apiService.Client.GetAsync(
                $"api/admin/users/{userId}");

            if (!response.IsSuccessStatusCode)
            {
                MessageBox.Show("User not found.");
                return;
            }

            var user = await response.Content.ReadFromJsonAsync<UserResponseDto>();

            if (user == null)
                return;

            UserNameTextBox.Text = user.UserName;
            EmailTextBox.Text = user.Email;
            PhoneNumberTextBox.Text = user.PhoneNumber;
        }

        private async void UpdateButton_Click(object sender, RoutedEventArgs e)
        {
            if (UsersComboBox.SelectedValue == null)
            {
                MessageBox.Show("Please select a user.");
                return;
            }

            if (string.IsNullOrWhiteSpace(UserNameTextBox.Text) ||
                string.IsNullOrWhiteSpace(EmailTextBox.Text))
            {
                MessageBox.Show("Please fill in all required fields.");
                return;
            }

            string userId = UsersComboBox.SelectedValue.ToString()!;

            var dto = new UpdateUserRequestDto
            {
                UserName = UserNameTextBox.Text,
                Email = EmailTextBox.Text,
                PhoneNumber = PhoneNumberTextBox.Text
            };

            var response = await _apiService.Client.PutAsJsonAsync(
                $"api/admin/users/{userId}", dto);

            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show("User updated successfully!");
                DialogResult = true;
                Close();
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                MessageBox.Show(error, "Update Failed");
            }
        }

       
    }
}