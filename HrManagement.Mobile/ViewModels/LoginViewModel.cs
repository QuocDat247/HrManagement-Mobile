using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HrManagement.Mobile.Services;
using HrManagement.Application.Authentication.Recovery;

namespace HrManagement.Mobile.ViewModels;

public partial class LoginViewModel : ObservableObject
{
    private readonly IMobileHrService _hrService;
    private readonly IMobileNavigationService _navigationService;

    [ObservableProperty]
    private string username = string.Empty;

    [ObservableProperty]
    private string displayName = string.Empty;

    [ObservableProperty]
    private string password = string.Empty;

    [ObservableProperty]
    private string confirmPassword = string.Empty;

    [ObservableProperty]
    private string? errorMessage;

    [ObservableProperty]
    private string? recoveryCode;

    [ObservableProperty]
    private bool isInitialized;

    [ObservableProperty]
    private bool isInitialOwnerSetupRequired;

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private bool isRecoveryFormVisible;

    [ObservableProperty]
    private bool isRecoveryCompleted;

    [ObservableProperty]
    private string recoveryCodeInput = string.Empty;

    [ObservableProperty]
    private string newRecoveryPassword = string.Empty;

    [ObservableProperty]
    private string confirmRecoveryPassword = string.Empty;

    [ObservableProperty]
    private string? newRecoveryCode;

    public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);
    public bool HasRecoveryCode => !string.IsNullOrWhiteSpace(RecoveryCode);
    public bool ShowInitializationRetry => !IsInitialized && !IsBusy;
    public bool ShowOwnerSetup =>
        IsInitialized && IsInitialOwnerSetupRequired && !HasRecoveryCode;
    public bool ShowLoginForm =>
        IsInitialized
        && !IsInitialOwnerSetupRequired
        && !HasRecoveryCode
        && !IsRecoveryFormVisible;
    public bool ShowRecoveryForm =>
        IsInitialized
        && !IsInitialOwnerSetupRequired
        && IsRecoveryFormVisible
        && !IsRecoveryCompleted;
    public bool ShowRecoverySuccess =>
        IsRecoveryCompleted
        && !string.IsNullOrWhiteSpace(NewRecoveryCode);

    public LoginViewModel(
        IMobileHrService hrService,
        IMobileNavigationService navigationService)
    {
        _hrService = hrService;
        _navigationService = navigationService;
    }

    partial void OnErrorMessageChanged(string? value) =>
        OnPropertyChanged(nameof(HasError));

    partial void OnRecoveryCodeChanged(string? value)
    {
        OnPropertyChanged(nameof(HasRecoveryCode));
        OnPropertyChanged(nameof(ShowOwnerSetup));
        OnPropertyChanged(nameof(ShowLoginForm));
    }

    partial void OnIsInitializedChanged(bool value)
    {
        OnPropertyChanged(nameof(ShowInitializationRetry));
        OnPropertyChanged(nameof(ShowOwnerSetup));
        OnPropertyChanged(nameof(ShowLoginForm));
    }

    partial void OnIsBusyChanged(bool value) =>
        OnPropertyChanged(nameof(ShowInitializationRetry));

    partial void OnIsRecoveryFormVisibleChanged(bool value)
    {
        OnPropertyChanged(nameof(ShowLoginForm));
        OnPropertyChanged(nameof(ShowRecoveryForm));
    }

    partial void OnIsRecoveryCompletedChanged(bool value)
    {
        OnPropertyChanged(nameof(ShowRecoveryForm));
        OnPropertyChanged(nameof(ShowRecoverySuccess));
    }

    partial void OnNewRecoveryCodeChanged(string? value) =>
        OnPropertyChanged(nameof(ShowRecoverySuccess));

    partial void OnIsInitialOwnerSetupRequiredChanged(bool value)
    {
        OnPropertyChanged(nameof(ShowOwnerSetup));
        OnPropertyChanged(nameof(ShowLoginForm));
    }

    [RelayCommand]
    public async Task InitializeAsync()
    {
        if (IsInitialized || IsBusy)
        {
            return;
        }

        IsBusy = true;
        ErrorMessage = null;

        try
        {
            await _hrService.InitializeDatabaseAsync();
            IsInitialOwnerSetupRequired =
                await _hrService.IsInitialOwnerSetupRequiredAsync();
            IsInitialized = true;
        }
        catch (Exception exception)
        {
            ErrorMessage =
                $"Không thể khởi tạo dữ liệu ứng dụng: {exception.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void ShowPasswordRecovery()
    {
        ErrorMessage = null;
        IsRecoveryFormVisible = true;
    }

    [RelayCommand]
    private void CancelPasswordRecovery()
    {
        ErrorMessage = null;
        RecoveryCodeInput = string.Empty;
        NewRecoveryPassword = string.Empty;
        ConfirmRecoveryPassword = string.Empty;
        IsRecoveryFormVisible = false;
    }

    [RelayCommand]
    private async Task RecoverOwnerPasswordAsync()
    {
        ErrorMessage = null;
        if (string.IsNullOrWhiteSpace(Username)
            || string.IsNullOrWhiteSpace(RecoveryCodeInput)
            || string.IsNullOrEmpty(NewRecoveryPassword))
        {
            ErrorMessage =
                "Vui lòng nhập tên đăng nhập, mã khôi phục và mật khẩu mới.";
            return;
        }

        if (!string.Equals(
                NewRecoveryPassword,
                ConfirmRecoveryPassword,
                StringComparison.Ordinal))
        {
            ErrorMessage = "Mật khẩu xác nhận không khớp.";
            return;
        }

        IsBusy = true;
        try
        {
            OwnerPasswordRecoveryResult result =
                await _hrService.RecoverOwnerPasswordAsync(
                    new OwnerPasswordRecoveryRequest(
                        Username,
                        RecoveryCodeInput,
                        NewRecoveryPassword));
            if (!result.IsSuccessful)
            {
                ErrorMessage =
                    result.ErrorMessage ?? "Không thể khôi phục tài khoản.";
                return;
            }

            if (string.IsNullOrWhiteSpace(result.NewRecoveryCode))
            {
                ErrorMessage =
                    "Đã đặt lại mật khẩu nhưng không nhận được mã khôi phục mới. "
                    + "Hãy liên hệ quản trị viên trước khi đóng ứng dụng.";
                return;
            }

            NewRecoveryCode = result.NewRecoveryCode;
            RecoveryCodeInput = string.Empty;
            NewRecoveryPassword = string.Empty;
            ConfirmRecoveryPassword = string.Empty;
            IsRecoveryCompleted = true;
        }
        catch (Exception exception)
        {
            ErrorMessage =
                $"Không thể khôi phục mật khẩu: {exception.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void AcknowledgeNewRecoveryCode()
    {
        NewRecoveryCode = null;
        IsRecoveryCompleted = false;
        IsRecoveryFormVisible = false;
        Password = string.Empty;
        ErrorMessage = null;
    }

    [RelayCommand]
    private async Task CreateInitialOwnerAsync()
    {
        ErrorMessage = null;

        if (string.IsNullOrWhiteSpace(Username)
            || string.IsNullOrWhiteSpace(DisplayName)
            || string.IsNullOrEmpty(Password))
        {
            ErrorMessage = "Vui lòng nhập đầy đủ thông tin.";
            return;
        }

        if (!string.Equals(Password, ConfirmPassword, StringComparison.Ordinal))
        {
            ErrorMessage = "Mật khẩu xác nhận không khớp.";
            return;
        }

        IsBusy = true;

        try
        {
            var result = await _hrService.CreateInitialOwnerAsync(
                Username,
                DisplayName,
                Password);

            if (!result.IsSuccessful)
            {
                ErrorMessage =
                    result.ErrorMessage ?? "Không thể tạo tài khoản quản trị.";
                return;
            }

            RecoveryCode = result.RecoveryCode;

            if (!HasRecoveryCode)
            {
                IsInitialOwnerSetupRequired = false;
                ErrorMessage =
                    "Tạo tài khoản thành công nhưng không nhận được mã khôi phục.";
            }
        }
        catch (Exception exception)
        {
            ErrorMessage =
                $"Không thể tạo tài khoản quản trị: {exception.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task LoginAsync()
    {
        ErrorMessage = null;

        if (string.IsNullOrWhiteSpace(Username)
            || string.IsNullOrEmpty(Password))
        {
            ErrorMessage = "Vui lòng nhập tên đăng nhập và mật khẩu.";
            return;
        }

        IsBusy = true;

        try
        {
            var result = await _hrService.LoginAsync(Username, Password);

            if (!result.IsSuccessful)
            {
                ErrorMessage =
                    result.ErrorMessage ?? "Không thể đăng nhập.";
                return;
            }

            if (result.MustChangePassword)
            {
                _hrService.SignOut();
                ErrorMessage =
                    "Tài khoản cần đổi mật khẩu trước khi sử dụng ứng dụng mobile. "
                    + "Hãy đổi mật khẩu trong ứng dụng desktop rồi đăng nhập lại.";
                return;
            }

            _navigationService.ShowMain();
        }
        catch (Exception exception)
        {
            ErrorMessage = $"Đăng nhập thất bại: {exception.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void AcknowledgeRecoveryCode()
    {
        RecoveryCode = null;
        IsInitialOwnerSetupRequired = false;
        Password = string.Empty;
        ConfirmPassword = string.Empty;
    }
}
