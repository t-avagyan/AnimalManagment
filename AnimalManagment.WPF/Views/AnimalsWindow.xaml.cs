using AnimalManagment.Application.DTOs;
using AnimalManagment.WPF.DTOs;
using AnimalManagment.WPF.Services;
using System.Net.Http.Json;
using System.Windows;
using System.Windows.Controls;

namespace AnimalManagment.WPF.Views
{
    /// <summary>
    /// Interaction logic for AnimalsWindow.xaml
    /// </summary>
    public partial class AnimalsWindow : Window
    {
        private readonly ApiService _apiService = new ApiService();

        private int _currentPage = 1;
        private const int PageSize = 10;
        private int _totalPages = 1;

        private Dictionary<int, string> _colorTranslations = new();
        private Dictionary<int, string> _genderTranslations = new();

        public AnimalsWindow()
        {
            InitializeComponent();

            Loaded += AnimalsWindow_Loaded;

        }

        private async void AddAnimalButton_Click(object sender, RoutedEventArgs e)
        {
            AddAnimalWindow addAnimalWindow = new AddAnimalWindow
            {
                Owner = this
            };

            bool? result = addAnimalWindow.ShowDialog();

            if (result == true)
            {
                _currentPage = 1;
                await LoadAnimalsAsync();
            }
        }

        private void LoadFilterOptions()
        {
            ColorFilterComboBox.Items.Clear();
            GenderFilterComboBox.Items.Clear();

            ColorFilterComboBox.Items.Add(new ComboBoxItem
            {
                Content = "All",
                Tag = ""
            });

            GenderFilterComboBox.Items.Add(new ComboBoxItem
            {
                Content = "All",
                Tag = ""
            });

            foreach (var item in _colorTranslations)
            {
                ColorFilterComboBox.Items.Add(new ComboBoxItem
                {
                    Content = item.Value,
                    Tag = item.Key.ToString()
                });
            }

            foreach (var item in _genderTranslations)
            {
                GenderFilterComboBox.Items.Add(new ComboBoxItem
                {
                    Content = item.Value,
                    Tag = item.Key.ToString()
                });
            }

            ColorFilterComboBox.SelectedIndex = 0;
            GenderFilterComboBox.SelectedIndex = 0;
        }

        private async Task LoadTranslationsAsync()
        {
            try
            {
                var response = await _apiService.Client.GetAsync(
                    $"api/admin/enum-translations?langCode={LanguageSession.LangCode}");

                if (!response.IsSuccessStatusCode)
                {
                    string error = await response.Content.ReadAsStringAsync();

                    MessageBox.Show($"Failed to load translations: {error}");
                    return;
                }

                var translations = await response.Content
                    .ReadFromJsonAsync<DTOs.EnumTranslationResponseDto>();

                if (translations == null)
                    return;

                _colorTranslations = translations.Colors.ToDictionary(
                    x => x.Value,
                    x => x.Translation);

                _genderTranslations = translations.Genders.ToDictionary(
                    x => x.Value,
                    x => x.Translation);

                LoadFilterOptions();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Translation error: {ex.Message}");
            }
        }

        private AnimalDisplayDto ConvertToDisplayDto(AnimalResponseDto animal)
        {
            int colorValue = Convert.ToInt32(animal.Color);
            int genderValue = Convert.ToInt32(animal.Gender);

            return new AnimalDisplayDto
            {
                Id = animal.Id,
                Name = animal.Name,
                Age = animal.Age,
                Weight = animal.Weight,
                Color = _colorTranslations.GetValueOrDefault(colorValue, animal.Color.ToString()),
                Gender = _genderTranslations.GetValueOrDefault(genderValue, animal.Gender.ToString()),
                IsActive = animal.IsActive,
                CreatedByUserId = animal.CreatedByUserId
            };
        }

        private async Task LoadAnimalsAsync()
        {
            try
            {
                var queryParameters = new List<string>
                {
                    $"PageNumber={_currentPage}",
                    $"PageSize={PageSize}"
                };

                string name = NameFilterTextBox.Text.Trim();

                if (!string.IsNullOrWhiteSpace(name))
                {
                    queryParameters.Add($"Name={Uri.EscapeDataString(name)}");
                }

                string? color = (ColorFilterComboBox.SelectedItem as ComboBoxItem)?.Tag?.ToString();

                if (!string.IsNullOrWhiteSpace(color) && color != "All")
                {
                    queryParameters.Add($"Color={Uri.EscapeDataString(color)}");
                }

                string? gender = (GenderFilterComboBox.SelectedItem as ComboBoxItem)?.Tag?.ToString();

                if (!string.IsNullOrWhiteSpace(gender) && gender != "All")
                {
                    queryParameters.Add($"Gender={Uri.EscapeDataString(gender)}");
                }

                string queryString = string.Join("&", queryParameters);

                var response = await _apiService.Client.GetAsync(
                    $"api/admin/animals?{queryString}");

                if (!response.IsSuccessStatusCode)
                {
                    string error = await response.Content.ReadAsStringAsync();

                    MessageBox.Show(
                        $"Status Code: {(int)response.StatusCode}\n" +
                        $"Error: {error}",
                        "API Error",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);

                    return;
                }

                var result = await response.Content.ReadFromJsonAsync<
                    PaginatedResponseDto<AnimalResponseDto>>();

                AnimalsDataGrid.ItemsSource = result?.Items?
                                                     .Select(ConvertToDisplayDto)
                                                     .ToList();

                _totalPages = result?.TotalPages ?? 1;

                PageInfoTextBlock.Text = $"Page {_currentPage} of {_totalPages}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error loading animals: {ex.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private async void AnimalsWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadTranslationsAsync();

            await LoadAnimalsAsync();
        }
        private async void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            _currentPage = 1;

            await LoadAnimalsAsync();
        }

        private async void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            NameFilterTextBox.Clear();

            ColorFilterComboBox.SelectedIndex = 0;
            GenderFilterComboBox.SelectedIndex = 0;

            _currentPage = 1;

            await LoadAnimalsAsync();
        }

        private async void ShowAllButton_Click(object sender, RoutedEventArgs e)
        {
            AnimalIdTextBox.Clear();

            NameFilterTextBox.Clear();
            ColorFilterComboBox.SelectedIndex = 0;
            GenderFilterComboBox.SelectedIndex = 0;

            _currentPage = 1;

            await LoadAnimalsAsync();
        }

        private async void PreviousButton_Click(object sender, RoutedEventArgs e)
        {
            if (_currentPage > 1)
            {
                _currentPage--;
                await LoadAnimalsAsync();
            }
        }

        private async void NextButton_Click(object sender, RoutedEventArgs e)
        {
            if (_currentPage < _totalPages)
            {
                _currentPage++;
                await LoadAnimalsAsync();
            }
        }

       
        private async void FindButton_Click(object sender, RoutedEventArgs e)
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

                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    MessageBox.Show(
                        $"Animal with ID {animalId} does not exist.",
                        "Not Found",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    AnimalsDataGrid.ItemsSource = null;
                    return;
                }

                response.EnsureSuccessStatusCode();

                var animal = await response.Content.ReadFromJsonAsync<AnimalResponseDto>();

                if (animal == null)
                {
                    MessageBox.Show("Animal not found.");
                    AnimalsDataGrid.ItemsSource = null;
                    return;
                }

                AnimalsDataGrid.ItemsSource = new List<AnimalDisplayDto>
                {
                    ConvertToDisplayDto(animal)
                };
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private async void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            AnimalIdTextBox.Clear();

            _currentPage = 1;

            await LoadTranslationsAsync();
            await LoadAnimalsAsync();
        }
    }
}
