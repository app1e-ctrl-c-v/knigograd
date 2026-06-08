using Knigograd.ClientWPF.Helpers;
using Knigograd.ClientWPF.Services;
using Knigograd.ClientWPF.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Knigograd.ClientWPF.Views
{
    /// <summary>
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        private readonly LoginViewModel _viewModel;

        public LoginWindow()
        {
            InitializeComponent();

            var apiService = new ApiService();
            var authService = new AuthService(apiService);
            _viewModel = new LoginViewModel(apiService, authService);
            DataContext = _viewModel;

            // Подписываемся на успешный вход
            _viewModel.LoginSuccess += OnLoginSuccess;
        }
        private void OnLoginSuccess()
        {
            // Закрываем окно входа
            Close();
        }
        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                var password = ((PasswordBox)sender).Password;
                _viewModel.Password = password;

            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            PasswordBox.PasswordChanged += PasswordBox_PasswordChanged;
        }

        private void UsernameBox_TextChanged_1(object sender, TextChangedEventArgs e)
        {
            if (_viewModel != null)
            {
                _viewModel.Username = UsernameBox.Text;
            }

        }
    }
}