using Knigograd.ClientWPF.Helpers;
using Knigograd.ClientWPF.Services;
using Knigograd.ClientWPF.Views;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Knigograd.ClientWPF.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly ApiService _apiService;
        private readonly AuthService _authService;

        private string _username;
        private string _password;
        private bool _isLoading;
        private string _errorMessage;

        public event Action LoginSuccess;

        public LoginViewModel(ApiService apiService, AuthService authService)
        {
            _apiService = apiService;
            _authService = authService;

            LoginCommand = new RelayCommand(async _ => await Login(), _ => CanLogin);
            GoToRegisterCommand = new RelayCommand(_ => GoToRegister());
        }

        public string Username
        {
            get => _username;
            set => SetProperty(ref _username, value);
        }

        public string Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }

        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        public bool CanLogin => !IsLoading && !string.IsNullOrWhiteSpace(Username) && !string.IsNullOrWhiteSpace(Password);

        public RelayCommand LoginCommand { get; }
        public RelayCommand GoToRegisterCommand { get; }

        private async Task Login()
        {
            IsLoading = true;
            ErrorMessage = null;

            try
            {
                System.Diagnostics.Debug.WriteLine($"Попытка входа: {Username}");

                var success = await _authService.Login(Username, Password);

                if (success)
                {
                    System.Diagnostics.Debug.WriteLine("Вход успешен!");

                    // Показываем главное окно
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        var mainWindow = new MainWindow(_apiService, _authService);
                        mainWindow.Show();

                        // Уведомляем об успешном входе для закрытия окна логина
                        LoginSuccess?.Invoke();
                    });
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("Ошибка входа: неверные учетные данные");
                    ErrorMessage = "Неверное имя пользователя или пароль";
                }
            } 
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка входа: {ex.Message}");
                ErrorMessage = $"Ошибка: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void GoToRegister()
        {
            var registerWindow = new RegisterWindow();
            registerWindow.Show();

            // Закрываем окно входа
            Application.Current.Windows[0]?.Close();
        }
    }
}