using Knigograd.ClientWPF.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Knigograd.ClientWPF.Services
{
    public class AuthService
    {
        private readonly ApiService _apiService;
        private User _currentUser;
        private string _token;

        public event Action OnAuthStateChanged;

        public AuthService(ApiService apiService)
        {
            _apiService = apiService;
            LoadSavedAuth();
        }

        public User CurrentUser => _currentUser;
        public bool IsAuthenticated => !string.IsNullOrEmpty(_token);
        public bool IsAdmin => IsAuthenticated && _currentUser?.IsAdmin == true; 
        public bool IsAuthor => IsAuthenticated;
        public async Task<bool> Login(string username, string password)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"AuthService.Login called for {username}");

                var response = await _apiService.Login(new LoginDto
                {
                    Username = username,
                    Password = password
                });

                System.Diagnostics.Debug.WriteLine($"Login response received. Token: {response.Token?.Length > 0}");

                _token = response.Token;
                _currentUser = response.User;

                _apiService.SetAuthToken(_token);
                SaveAuth();

                System.Diagnostics.Debug.WriteLine($"User logged in: {_currentUser?.Username}, Role: {_currentUser?.RoleName}");

                OnAuthStateChanged?.Invoke();

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Login error: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> Register(string username, string password, string bio)
        {
            try
            {
                var response = await _apiService.Register(new RegisterDto
                {
                    Username = username,
                    Password = password,
                    Bio = bio
                });

                _token = response.Token;
                _currentUser = response.User;

                _apiService.SetAuthToken(_token);
                SaveAuth();
                OnAuthStateChanged?.Invoke();

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Register error: {ex.Message}");
                return false;
            }
        }

        public void Logout()
        {
            _token = null;
            _currentUser = null;
            _apiService.ClearAuthToken();
            ClearSavedAuth();
            OnAuthStateChanged?.Invoke();
        }

        private void SaveAuth()
        {
            try
            {
                var cleanToken = _token?.Replace("\0", "");
                Properties.Settings.Default.Token = cleanToken ?? "";
                Properties.Settings.Default.UserId = _currentUser?.UserId ?? 0;
                Properties.Settings.Default.Username = _currentUser?.Username ?? "";
                Properties.Settings.Default.Save();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"SaveAuth error: {ex.Message}");
            }

        }

        private void LoadSavedAuth()
        {
            try
            {
                if (!Properties.Settings.Default.IsInitialized())
                {
                    ClearSavedAuth();
                    return;
                }

                _token = Properties.Settings.Default.Token;
                if (!string.IsNullOrEmpty(_token) && (_token.Contains('\0') || _token.Contains('\u001f')))
                {
                    ClearSavedAuth();
                    _token = null;
                    return;
                }

                if (!string.IsNullOrEmpty(_token))
                {
                    _apiService.SetAuthToken(_token);
                    _currentUser = new User
                    {
                        UserId = Properties.Settings.Default.UserId,
                        Username = Properties.Settings.Default.Username ?? "",
                        RoleName = Properties.Settings.Default.RoleName ?? ""
                    };
                    OnAuthStateChanged?.Invoke();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"LoadSavedAuth error: {ex.Message}");
                ClearSavedAuth();
            }
        }

        private void ClearSavedAuth()
        {
            Properties.Settings.Default.Token = "";
            Properties.Settings.Default.UserId = 0;
            Properties.Settings.Default.Username = "";
            Properties.Settings.Default.RoleName = "";
            Properties.Settings.Default.Save();
        }
    }
}
