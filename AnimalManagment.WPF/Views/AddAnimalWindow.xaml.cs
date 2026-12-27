using AnimalManagment.Domain.Enums;
using AnimalManagment.WPF.DTOs;
using AnimalManagment.WPF.Services;
using System.Net.Http.Json;
using System.Windows;

namespace AnimalManagment.WPF.Views
{
    public partial class AddAnimalWindow : Window
    {
        private readonly ApiService _apiService = new ApiService();

        public AddAnimalWindow()
        {
            InitializeComponent();

            ColorComboBox.ItemsSource = Enum.GetValues<AnimalColor>();
            GenderComboBox.ItemsSource = Enum.GetValues<AnimalGender>();

            ColorComboBox.SelectedIndex = 0;
            GenderComboBox.SelectedIndex = 0;
        }

        private async void AddButton_Click(object sender, RoutedEventArgs e)
        {
            string name = NameTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(name) || name.Length < 2 || name.Length > 100)
            {
                MessageBox.Show("Name must contain 2-100 characters.");
                return;
            }

            if (!int.TryParse(AgeTextBox.Text, out int age) || age < 0 || age > 600)
            {
                MessageBox.Show("Age must be between 0 and 600.");
                return;
            }

            if (!double.TryParse(WeightTextBox.Text, out double weight) || weight <= 0)
            {
                MessageBox.Show("Weight must be greater than 0.");
                return;
            }

            if (ColorComboBox.SelectedItem == null ||
                GenderComboBox.SelectedItem == null)
            {
                MessageBox.Show("Please select color and gender.");
                return;
            }

            var animal = new CreateAnimalDto
            {
                Name = name,
                Age = age,
                Weight = weight,
                Color = (AnimalColor)ColorComboBox.SelectedItem,
                Gender = (AnimalGender)GenderComboBox.SelectedItem
            };

            AddButton.IsEnabled = false;

            try
            {
                var response = await _apiService.Client.PostAsJsonAsync(
                    "api/admin/animals",
                    animal);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show(
                        "Animal added successfully!",
                        "Success",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    DialogResult = true;
                    Close();
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();

                    MessageBox.Show(
                        $"Failed to add animal.\n{error}",
                        "Error",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error: {ex.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            finally
            {
                AddButton.IsEnabled = true;
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}