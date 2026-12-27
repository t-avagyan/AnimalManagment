using AnimalManagment.Application.DTOs;
using AnimalManagment.Domain.Enums;
using AnimalManagment.WPF.Services;
using System.Net.Http.Json;
using System.Windows;

namespace AnimalManagment.WPF.Views
{
    /// <summary>
    /// Interaction logic for UpdateAnimalWindow.xaml
    /// </summary>
    public partial class UpdateAnimalWindow : Window
    {
        private readonly ApiService _apiService = new ApiService();
        private byte[] _rowVersion = [];

        public UpdateAnimalWindow()
        {
            InitializeComponent();

            ColorComboBox.ItemsSource = Enum.GetValues<AnimalColor>();
            GenderComboBox.ItemsSource = Enum.GetValues<AnimalGender>();

            ColorComboBox.SelectedIndex = 0;
            GenderComboBox.SelectedIndex = 0;
        }

        private async void LoadAnimalButton_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(AnimalIdTextBox.Text, out int animalId) || animalId <= 0)
            {
                MessageBox.Show("Please enter a valid animal ID.");
                return;
            }

            try
            {
                var response = await _apiService.Client.GetAsync(
                    $"api/admin/animals/{animalId}");

                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Animal not found.");
                    return;
                }

                var animal = await response.Content.ReadFromJsonAsync<AnimalResponseDto>();

                if (animal == null)
                {
                    MessageBox.Show("Animal not found.");
                    return;
                }

                NameTextBox.Text = animal.Name;
                AgeTextBox.Text = animal.Age.ToString();
                WeightTextBox.Text = animal.Weight.ToString();

                ColorComboBox.SelectedItem = animal.Color;
                GenderComboBox.SelectedItem = animal.Gender;
                
                _rowVersion = animal.RowVersion;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private async void UpdateButton_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(AnimalIdTextBox.Text, out int animalId) || animalId <= 0)
            {
                MessageBox.Show("Please enter a valid animal ID.");
                return;
            }

            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show("Name is required.");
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

            if (_rowVersion.Length == 0)
            {
                MessageBox.Show("Please load the animal first.");
                return;
            }

            var animal = new UpdateAnimalDto
            {
                Name = NameTextBox.Text.Trim(),
                Age = age,
                Weight = weight,
                Color = (AnimalColor)ColorComboBox.SelectedItem,
                Gender = (AnimalGender)GenderComboBox.SelectedItem,
                RowVersion = _rowVersion
            };

            try
            {
                var response = await _apiService.Client.PutAsJsonAsync(
                    $"api/admin/animals/{animalId}", animal);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Animal updated successfully!");
                    DialogResult = true;
                    Close();
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();

                    MessageBox.Show(
                        $"Failed to update animal.\n{error}",
                        "Error",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

    }
}
