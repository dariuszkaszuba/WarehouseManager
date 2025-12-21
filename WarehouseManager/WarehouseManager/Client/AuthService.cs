using Blazored.LocalStorage;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Components.Authorization;

namespace WarehouseManager.Client
{
    public class AuthService
    {
        private readonly ILocalStorageService _localStorageService;
        private readonly AuthStateProvider _authStateProvider;

        public bool IsLoggedIn { get; private set; }

        public string Role { get; private set; } = "";

        public AuthService(
            ILocalStorageService localStorageService,
            AuthenticationStateProvider authStateProvider)
        {
            _localStorageService = localStorageService;
            _authStateProvider = (AuthStateProvider)authStateProvider;
        }

        public async Task<bool> Login(string username, string password)
        {
            if (username == "admin" && password == "123")
            {
                IsLoggedIn = true;
                Role = "Admin";
                await _localStorageService.SetItemAsync("isLoggedIn", true);
                await _localStorageService.SetItemAsync("role", Role);
                _authStateProvider.NotifyUserAuthentication();
                return true;
            }

            if (username == "user" && password == "123")
            {
                IsLoggedIn = true;
                Role = "Magazynier";

                await _localStorageService.SetItemAsync("isLoggedIn", true);
                await _localStorageService.SetItemAsync("role", Role);

                _authStateProvider.NotifyUserAuthentication();
                return true;
            }

            return false;
        }

        public async Task Logout()
        {
            IsLoggedIn = false;
            await _localStorageService.RemoveItemAsync("isLoggedIn");
            _authStateProvider.NotifyUserLogout();
        }

        public async Task LoadLoginStateAsync()
        {
            IsLoggedIn = await _localStorageService.GetItemAsync<bool>("isLoggedIn");
            Role = await _localStorageService.GetItemAsync<string>("role") ?? "";
            //IsLoggedIn = saved == true;
        }

    }
}
