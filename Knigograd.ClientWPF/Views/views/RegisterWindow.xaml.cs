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
    /// Логика взаимодействия для RegisterWindow.xaml
    /// </summary>
    public partial class RegisterWindow : Window
    {
        private readonly RegisterViewModel _viewModel;
        public RegisterWindow()
        {
            InitializeComponent();  // Инициализация сервисов
            var apiService = new ApiService();
            var authService = new AuthService(apiService);

            // Создание ViewModel и установка DataContext
            _viewModel = new RegisterViewModel(authService);
            DataContext = _viewModel;
        }

        /// Обработчик события загрузки окна
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // Подписываемся на события изменения пароля
            PasswordBox.PasswordChanged += PasswordBox_PasswordChanged;
            ConfirmPasswordBox.PasswordChanged += ConfirmPasswordBox_PasswordChanged;
        }

        /// Обработчик изменения пароля
        /// Синхронизирует значение из PasswordBox с ViewModel
        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                _viewModel.Password = ((PasswordBox)sender).Password;
            }
        }

        /// Обработчик изменения подтверждения пароля
        /// Синхронизирует значение из ConfirmPasswordBox с ViewModel
        private void ConfirmPasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (_viewModel != null)
            {
                _viewModel.ConfirmPassword = ((PasswordBox)sender).Password;
            }
        }
        /// Обработчик закрытия окна
        /// Отписываемся от событий для предотвращения утечек памяти
        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            PasswordBox.PasswordChanged -= PasswordBox_PasswordChanged;
            ConfirmPasswordBox.PasswordChanged -= ConfirmPasswordBox_PasswordChanged;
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
