using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HrManagement.Application.Dashboard;
using HrManagement.Mobile.Services;

namespace HrManagement.Mobile.ViewModels;

public partial class DashboardViewModel : ObservableObject
{
    private readonly IMobileHrService _hrService;
    private readonly IMobileNavigationService _navigationService;

    [ObservableProperty]
    private DashboardSummary? summary;

    [ObservableProperty]
    private string? errorMessage;

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private bool hasLoaded;

    public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);
    public bool ShowInitialError => !HasLoaded && HasError;

    public DashboardViewModel(
        IMobileHrService hrService,
        IMobileNavigationService navigationService)
    {
        _hrService = hrService;
        _navigationService = navigationService;
    }

    partial void OnErrorMessageChanged(string? value)
    {
        OnPropertyChanged(nameof(HasError));
        OnPropertyChanged(nameof(ShowInitialError));
    }

    partial void OnHasLoadedChanged(bool value) =>
        OnPropertyChanged(nameof(ShowInitialError));

    [RelayCommand]
    private async Task LoadAsync()
    {
        if (IsBusy)
        {
            return;
        }

        IsBusy = true;
        ErrorMessage = null;

        try
        {
            Summary = await _hrService.GetDashboardSummaryAsync();
            HasLoaded = true;
        }
        catch (Exception exception)
        {
            ErrorMessage =
                $"Không thể tải dữ liệu tổng quan: {exception.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void SignOut()
    {
        _hrService.SignOut();
        _navigationService.ShowLogin();
    }
}
