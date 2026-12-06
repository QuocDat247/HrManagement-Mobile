using HrManagement.Mobile.ViewModels;

namespace HrManagement.Mobile.Views;

public partial class LoginPage : ContentPage
{
    private readonly LoginViewModel _viewModel;

    public LoginPage(LoginViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (!_viewModel.IsInitialized)
        {
            await _viewModel.InitializeAsync();
        }
    }

    protected override bool OnBackButtonPressed()
    {
        if (_viewModel.ShowRecoverySuccess)
        {
            Dispatcher.Dispatch(
                async () =>
                    await DisplayAlert(
                        "Lưu mã khôi phục",
                        "Hãy lưu mã khôi phục mới rồi xác nhận để tiếp tục.",
                        "Đóng"));
            return true;
        }

        return base.OnBackButtonPressed();
    }
}
