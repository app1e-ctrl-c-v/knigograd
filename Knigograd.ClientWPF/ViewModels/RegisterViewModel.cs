using Knigograd.ClientWPF.Helpers;
using Knigograd.ClientWPF.Services;
using Knigograd.ClientWPF.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Knigograd.ClientWPF.ViewModels
{
    public class RegisterViewModel : BaseViewModel
    {
        private readonly AuthService _authService;

        private string _username;
        private string _password;
        private string _confirmPassword;
        private string _bio;
        private bool _isLoading;
        private string _errorMessage;

        public RegisterViewModel(AuthService authService)
        {
            _authService = authService;
            RegisterCommand = new RelayCommand(async _ => await Register(), _ => CanRegister);
            GoToLoginCommand = new RelayCommand(_ => GoToLogin());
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

        public string ConfirmPassword
        {
            get => _confirmPassword;
            set => SetProperty(ref _confirmPassword, value);
        }

        public string Bio
        {
            get => _bio;
            set => SetProperty(ref _bio, value);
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

        public bool CanRegister => !IsLoading &&
                                    !string.IsNullOrWhiteSpace(Username) &&
                                    !string.IsNullOrWhiteSpace(Password) &&
                                    Password == ConfirmPassword &&
                                    Username.Length >= 3;

        public RelayCommand RegisterCommand { get; }
        public RelayCommand GoToLoginCommand { get; }

        private async Task Register()
        {
            IsLoading = true;
            ErrorMessage = null;

            try
            {
                var success = await _authService.Register(Username, Password, Bio);

                if (success)
                {
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        var mainWindow = new MainWindow();
                        mainWindow.Show();
                        Application.Current.Windows[0]?.Close();
                    });
                }
                else
                {
                    ErrorMessage = "Ошибка при регистрации. Возможно, имя пользователя уже занято.";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void GoToLogin()
        {
            var loginWindow = new LoginWindow();
            loginWindow.Show();
            Application.Current.Windows[0]?.Close();
        }
    }
}