using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Shaunebu.MAUI.FormsManager.Abstractions;
using Shaunebu.MAUI.FormsManager.ViewModels;
using System.Windows.Input;

namespace Shaunebu.MAUI.FormsManager.Client.ViewModels;

public partial class UserRegistrationViewModel : DynamicFormViewModel
{
    [ObservableProperty]
    private string _basicEntryText;

    [ObservableProperty]
    private string _basicEditorText;

    [ObservableProperty]
    private string _richContentText;

    [ObservableProperty]
    private int _pickerIndex;

    [ObservableProperty]
    private DateTime _selectedDate = DateTime.Today;

    [ObservableProperty]
    private TimeSpan _selectedTime = DateTime.Now.TimeOfDay;

    [ObservableProperty]
    private bool _isTermsAccepted;

    [ObservableProperty]
    private bool _areNotificationsEnabled = true;

    [ObservableProperty]
    private bool _isMaleSelected;

    [ObservableProperty]
    private bool _isFemaleSelected;

    [ObservableProperty]
    private double _volumeLevel = 50;

    [ObservableProperty]
    private double _quantity = 1;

    [ObservableProperty]
    private double _loadingProgress = 0.65;

    [ObservableProperty]
    private bool _isLoading = true;

    [ObservableProperty]
    private string _searchQuery;

    [ObservableProperty]
    private bool _isRefreshing;

    [ObservableProperty]
    private byte[] _signatureImage;

    // Collections para los bindings de tu JSON
    [ObservableProperty]
    private List<string> _itemsList = new() { "Item 1", "Item 2", "Item 3" };

    [ObservableProperty]
    private List<string> _simpleItems = new() { "Simple 1", "Simple 2", "Simple 3" };

    [ObservableProperty]
    private List<string> _carouselItems = new() { "Carousel 1", "Carousel 2", "Carousel 3" };

    private readonly IFormHistoryManager _historyManager;

    public UserRegistrationViewModel(IFormHistoryManager historyManager = null)
    {
        _historyManager = historyManager;

        // ✅ CORREGIDO: Registrar comandos como AsyncRelayCommand para métodos async
        RegisterCommand("PrimaryCommand", new AsyncRelayCommand(PrimaryAction));
        RegisterCommand("SecondaryCommand", new AsyncRelayCommand(SecondaryAction));
        RegisterCommand("SettingsCommand", new AsyncRelayCommand(OpenSettings));
        RegisterCommand("SaveStateCommand", new AsyncRelayCommand(SaveFormState));
        RegisterCommand("LoadStateCommand", new AsyncRelayCommand(LoadFormState));
        RegisterCommand("ResetCommand", new RelayCommand(ResetForm));
    }

    private async Task PrimaryAction()
    {
        await ShowAlert("Primary Action Executed! 🚀");
    }

    private async Task SecondaryAction()
    {
        await ShowAlert("Secondary Action Executed! ⚡");
    }

    private async Task OpenSettings()
    {
        await ShowAlert("Settings would open here! ⚙️");
    }

    private async Task SaveFormState()
    {
        if (_historyManager != null)
        {
            try
            {
                await _historyManager.SaveFormState("UltimateFormsDemo", this, "manual-save");
                await ShowAlert("Form state saved successfully! 💾");
            }
            catch (Exception ex)
            {
                await ShowAlert($"Save failed: {ex.Message}");
            }
        }
        else
        {
            await ShowAlert("History manager not available");
        }
    }

    private async Task LoadFormState()
    {
        if (_historyManager != null)
        {
            try
            {
                var state = await _historyManager.LoadFormState("UltimateFormsDemo");
                if (state != null)
                {
                    await ShowAlert($"Loaded state from {state.Timestamp:g}");
                }
                else
                {
                    await ShowAlert("No previous state found");
                }
            }
            catch (Exception ex)
            {
                await ShowAlert($"Load failed: {ex.Message}");
            }
        }
        else
        {
            await ShowAlert("History manager not available");
        }
    }

    private void ResetForm()
    {
        BasicEntryText = string.Empty;
        BasicEditorText = string.Empty;
        RichContentText = string.Empty;
        PickerIndex = -1;
        SelectedDate = DateTime.Today;
        SelectedTime = DateTime.Now.TimeOfDay;
        IsTermsAccepted = false;
        AreNotificationsEnabled = true;
        IsMaleSelected = false;
        IsFemaleSelected = false;
        VolumeLevel = 50;
        Quantity = 1;
        LoadingProgress = 0.65;
        SearchQuery = string.Empty;
        IsRefreshing = false;

        // Mostrar mensaje (pero no async en método void)
        _ = ShowAlert("Form reset successfully! 🔄");
    }

    private async Task ShowAlert(string message)
    {
        await MainThread.InvokeOnMainThreadAsync(async () =>
        {
            await Application.Current.MainPage.DisplayAlert("Info", message, "OK");
        });
    }
}