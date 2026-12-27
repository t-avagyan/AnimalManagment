using AnimalManagment.WPF.Services;
using System.Windows;
using System.Windows.Controls;

namespace AnimalManagment.WPF.Views
{
    public partial class AdminWindow : Window
    {
        public AdminWindow()
        {
            InitializeComponent();

            WelcomeTextBlock.Text =
                $"Welcome, {UserSession.UserName}!";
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

        private void AnimalExecuteButton_Click(object sender, RoutedEventArgs e)
        {
            if (AnimalActionsComboBox.SelectedIndex == 0)
            {
                MessageBox.Show("Please select an animal action.");
                return;
            }

            string selectedAction =
                ((ComboBoxItem)AnimalActionsComboBox.SelectedItem).Content.ToString()!;

            switch (selectedAction)
            {
                case "View Animals":
                    AnimalsWindow animalsWindow = new AnimalsWindow();
                    animalsWindow.ShowDialog();
                    break;

                case "Add Animal":
                    AddAnimalWindow addAnimalWindow = new AddAnimalWindow();

                    if (addAnimalWindow.ShowDialog() == true)
                    {
                        AnimalsWindow refreshedAnimalsWindow = new AnimalsWindow();
                        refreshedAnimalsWindow.ShowDialog();
                    }

                    break;

                case "Update Animal":
                    UpdateAnimalWindow updateAnimalWindow = new UpdateAnimalWindow();

                    if (updateAnimalWindow.ShowDialog() == true)
                    {
                        AnimalsWindow updatedAnimalsWindow = new AnimalsWindow();
                        updatedAnimalsWindow.ShowDialog();
                    }

                    break;

                case "Close Animal":
                    CloseAnimalWindow closeAnimalWindow = new CloseAnimalWindow();

                    if (closeAnimalWindow.ShowDialog() == true)
                    {
                        AnimalsWindow refreshedAnimalsWindow = new AnimalsWindow();
                        refreshedAnimalsWindow.ShowDialog();
                    }
                                  
                    break;

                case "Reopen Animal":
                    ReopenAnimalWindow reopenAnimalWindow = new ReopenAnimalWindow();

                    if (reopenAnimalWindow.ShowDialog() == true)
                    {
                        AnimalsWindow refreshedAnimalsWindow = new AnimalsWindow();
                        refreshedAnimalsWindow.ShowDialog();
                    }

                    break;
            }

        }

        private void UserExecuteButton_Click(object sender, RoutedEventArgs e)
        {
            if (UserActionsComboBox.SelectedItem is not ComboBoxItem selectedItem)
                return;

            string action = selectedItem.Content.ToString()!;

            switch (action)
            {
                case "View Users":
                    UserWindow userWindow = new UserWindow();
                    userWindow.ShowDialog();
                    break;

                case "Update User":
                    UpdateUserWindow updateUserWindow = new UpdateUserWindow();

                    if (updateUserWindow.ShowDialog() == true)
                    {
                        UserWindow refreshUserWindow = new UserWindow();
                        refreshUserWindow.ShowDialog();
                    }
                    break;

                case "Delete User":
                    DeleteUserWindow deleteUserWindow = new DeleteUserWindow();

                    if (deleteUserWindow.ShowDialog() == true)
                    {
                        UserWindow refreshUserWindow = new UserWindow();
                        refreshUserWindow.ShowDialog();
                    }
                    break;

                default:
                    MessageBox.Show("Please select an action.");
                    break;
            }
        }

        private void LanguageComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (LanguageComboBox.SelectedItem is ComboBoxItem selectedItem &&
                selectedItem.Tag is string languageCode)
            {
                LanguageSession.LangCode = languageCode switch
                {
                    "hy" => 1,
                    "en" => 2,
                    "ru" => 3,
                    _ => 1
                };
            }
        }
    }
}