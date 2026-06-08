using Knigograd.ClientWPF.Services;
using Knigograd.ClientWPF.ViewModels;
using Knigograd.ClientWPF.Views;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace Knigograd.ClientWPF
{
    /// <summary>
    /// Логика взаимодействия для App.xaml
    /// </summary>
    public partial class App : Application
    {
        private IServiceProvider _serviceProvider;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            var apiService = new ApiService();
            var authService = new AuthService(apiService);

            // Проверяем, авторизован ли пользователь
            if (authService.IsAuthenticated)
            {
                var mainWindow = new MainWindow(apiService, authService);
                mainWindow.Show();
            }
            else
            {
                var loginWindow = new LoginWindow();
                loginWindow.Show();
            }
        }
    }
}
