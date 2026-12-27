using AnimalManagment.WPF.DTOs;
using AnimalManagment.WPF.Services;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace AnimalManagment.WPF.Views
{
    public partial class RegisterWindow : Window
    {
        private readonly AuthService _authService;

        public RegisterWindow()
        {
            InitializeComponent();
            _authService = new AuthService();
        }

        private async void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameTextBox.Text.Trim();
            string email = EmailTextBox.Text.Trim();
            string phoneNumber = PhoneNumberTextBox.Text.Trim();
            string password = PasswordBox.Password;
            string confirmPassword = ConfirmPasswordBox.Password;

            if (password != confirmPassword)
            {
                MessageBox.Show("Passwords do not match.");
                return;
            }

            var dto = new RegisterRequestDto
            {
                UserName = username,
                Email = email,
                PhoneNumber = phoneNumber,
                Password = password
            };

            if (!ValidateDto(dto))
            {
                return;
            }

            RegisterButton.IsEnabled = false;

            try
            {
                bool result = await _authService.RegisterAsync(dto);

                if (!result)
                {
                    MessageBox.Show("Registration failed.");
                    return;
                }

                MessageBox.Show("Registration successful!");

                LoginWindow loginWindow = new LoginWindow();
                loginWindow.Show();

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
            }
            finally
            {
                RegisterButton.IsEnabled = true;
            }
        }

        private void BackToLoginButton_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();

            Close();
        }

        private bool ValidateDto(RegisterRequestDto dto)
        {
            var context = new ValidationContext(dto);
            var results = new List<ValidationResult>();

            bool isValid = Validator.TryValidateObject(
                dto,
                context,
                results,
                true);

            if (!isValid)
            {
                string errors = string.Join(
                    "\n",
                    results.Select(x => x.ErrorMessage));

                MessageBox.Show(errors, "Validation Error");

                return false;
            }

            return true;
        }
    }
}