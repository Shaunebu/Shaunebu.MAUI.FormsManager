using Shaunebu.MAUI.FormsManager.Abstractions;
using Shaunebu.MAUI.FormsManager.Client.ViewModels;

namespace Shaunebu.MAUI.FormsManager.Client;

public partial class MainPage : ContentPage
{
    private readonly INavigationService _navigationService;
    private readonly IServiceProvider _serviceProvider;

    public MainPage(INavigationService navigationService, IServiceProvider serviceProvider)
    {
        _navigationService = navigationService;
        _serviceProvider = serviceProvider;
        InitializeComponent();
    }

    private async void OnUserRegistrationClicked(object sender, EventArgs e)
    {
        try
        {
            var viewModel = _serviceProvider.GetService<UserRegistrationViewModel>();
            await _navigationService.NavigateToFormAsync("forms/userForm.json", viewModel);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Could not load form: {ex.Message}", "OK");
        }
    }

    private async void OnContactFormClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Coming Soon", "Contact form will be implemented next!", "OK");
    }

    private async void OnSettingsFormClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Coming Soon", "Settings form will be implemented next!", "OK");
    }
}
