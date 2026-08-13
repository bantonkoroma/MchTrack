using MchTrack.Mobile.Services;

namespace MchTrack.Mobile;

public partial class ManageUsersPage : ContentPage
{
    private readonly ApiClient _apiClient;
    private List<string> _availableRoles = new();

    public ManageUsersPage(ApiClient apiClient)
    {
        InitializeComponent();
        _apiClient = apiClient;
        Loaded += OnPageLoaded;
    }

    private async void OnPageLoaded(object? sender, EventArgs e)
    {
        Loaded -= OnPageLoaded;
        _availableRoles = await SafeGetRolesAsync();
        await LoadAsync();
    }

    private async Task<List<string>> SafeGetRolesAsync()
    {
        try { return await _apiClient.GetRolesAsync(); }
        catch { return new List<string>(); }
    }

    private async void OnRefreshing(object? sender, EventArgs e)
    {
        await LoadAsync();
        RefreshViewControl.IsRefreshing = false;
    }

    private async Task LoadAsync()
    {
        LoadingIndicator.IsRunning = true;
        EmptyStateLabel.Text = "";

        try
        {
            var users = await _apiClient.GetUsersAsync();
            var display = users.Select(u => new ManagedUserDisplay
            {
                Id = u.Id,
                Email = u.Email,
                FullName = u.FullName,
                IsActive = u.IsActive,
                Roles = u.Roles
            }).ToList();

            UsersCollectionView.ItemsSource = display;
            EmptyStateLabel.Text = display.Count == 0 ? "No users found." : "";
        }
        catch (Exception ex)
        {
            EmptyStateLabel.Text = $"Could not load users: {ex.Message}";
        }
        finally
        {
            LoadingIndicator.IsRunning = false;
        }
    }

    private async void OnToggleStatusClicked(object? sender, EventArgs e)
    {
        if (sender is not Button button || button.BindingContext is not ManagedUserDisplay user)
            return;

        var newStatus = !user.IsActive;
        var confirmed = await DisplayAlert(
            newStatus ? "Activate User" : "Deactivate User",
            $"{(newStatus ? "Activate" : "Deactivate")} {user.FullName}?",
            "Yes", "Cancel");

        if (!confirmed) return;

        var success = await _apiClient.UpdateUserStatusAsync(user.Id, newStatus);
        if (success)
            await LoadAsync();
        else
            await AppAlert.Error("Error", "Could not update user status.");
    }

    private async void OnChangeRoleClicked(object? sender, EventArgs e)
    {
        if (sender is not Button button || button.BindingContext is not ManagedUserDisplay user)
            return;

        if (_availableRoles.Count == 0)
        {
            await AppAlert.Error("Error", "Could not update user status.");
            return;
        }

        var choice = await DisplayActionSheet($"Set role for {user.FullName}", "Cancel", null, _availableRoles.ToArray());
        if (string.IsNullOrEmpty(choice) || choice == "Cancel") return;

        var success = await _apiClient.UpdateUserRoleAsync(user.Id, choice);
        if (success)
            await LoadAsync();
        else
            await AppAlert.Error("Error", "Could not update role.");
    }
    private async void OnAddUserClicked(object? sender, EventArgs e)
    {
        var page = new AddUserPage(_apiClient);
        await Navigation.PushAsync(page);
        await LoadAsync(); // refresh the list when returning
    }

    private async void OnEditClicked(object? sender, EventArgs e)
    {
        if (sender is not Button button || button.BindingContext is not ManagedUserDisplay user)
            return;

        var page = new EditUserPage(_apiClient, user);
        await Navigation.PushAsync(page);
        await LoadAsync();
    }

    private async void OnAddVillageClicked(object? sender, EventArgs e)
    {
        var page = new AddVillagePage(_apiClient);
        await Navigation.PushAsync(page);
    }
}