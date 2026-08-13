using MchTrack.Mobile.Services;
using Microsoft.Extensions.DependencyInjection;

namespace MchTrack.Mobile
{
    public partial class App : Application
    {
        private readonly IServiceProvider _serviceProvider;

        public App(IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _serviceProvider = serviceProvider;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = new Window(new AppLoadingPage());

            // Fire off the startup check without blocking window creation.
            _ = InitializeStartupPageAsync(window);

            return window;
        }

        private async Task InitializeStartupPageAsync(Window window)
        {
            var apiClient = _serviceProvider.GetRequiredService<ApiClient>();
            var token = await apiClient.GetStoredTokenAsync();

            if (!string.IsNullOrEmpty(token))
            {
                apiClient.SetToken(token);

                var email = await SecureStorage.GetAsync("user_email") ?? "User";
                var rolesRaw = await SecureStorage.GetAsync("user_roles") ?? "";
                var roles = rolesRaw.Split(',', StringSplitOptions.RemoveEmptyEntries);

                window.Page = new NavigationPage(new HomePage(email, roles));
            }
            else
            {
                window.Page = new SplashPage(apiClient);
            }
        }
    }
}