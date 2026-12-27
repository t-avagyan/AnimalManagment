using AnimalManagment.Application.DTOs;
using AnimalManagment.WPF.Services;
using System.Net.Http.Json;
using System.Windows;

namespace AnimalManagment.WPF.Views
{
    public partial class CloseAnimalWindow : Window
    {
        private readonly ApiService _apiService = new ApiService();

        public CloseAnimalWindow()
        {
            InitializeComponent();
        }

        private async void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(AnimalIdTextBox.Text, out int animalId) || animalId <= 0)
            {
                MessageBox.Show("Please enter a valid animal ID.");
                return;
            }

            var confirmation = MessageBox.Show(
                $"Are you sure you want to close animal with ID {animalId}?",
                "Confirm Close",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (confirmation != MessageBoxResult.Yes)
                return;

            try
            {
                var getResponse = await _apiService.Client.GetAsync(
                    $"api/admin/animals/{animalId}");

                if (!getResponse.IsSuccessStatusCode)
                {
                    MessageBox.Show("Animal not found.");
                    return;
                }

                var animal = await getResponse.Content.ReadFromJsonAsync<AnimalResponseDto>();

                if (animal == null)
                {
                    MessageBox.Show("Animal not found.");
                    return;
                }

                var closeDto = new
                {
                    RowVersion = animal.RowVersion
                };

                var response = await _apiService.Client.PatchAsJsonAsync(
                    $"api/admin/animals/{animalId}/close",
                    closeDto);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Animal closed successfully!");
                    DialogResult = true;
                    Close();
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();

                    MessageBox.Show(
                        $"Failed to close animal.\n{error}",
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