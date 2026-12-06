using HrManagement.Domain.Employees;
using HrManagement.Mobile.ViewModels;

namespace HrManagement.Mobile.Views;

public partial class EmployeesPage : ContentPage
{
    private readonly EmployeesViewModel _viewModel;

    public EmployeesPage(EmployeesViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (!_viewModel.HasLoaded)
        {
            await _viewModel.LoadCommand.ExecuteAsync(null);
        }
    }

    private async void OnFilterChanged(
        object? sender,
        EventArgs e)
    {
        if (_viewModel.HasLoaded)
        {
            await _viewModel.LoadCommand.ExecuteAsync(null);
        }
    }

    private async void OnAddEmployeeClicked(
        object? sender,
        EventArgs e)
    {
        var formPage = new EmployeeFormPage(_viewModel.HrService);
        await Navigation.PushModalAsync(formPage);

        if (formPage.WasSaved)
        {
            await _viewModel.LoadCommand.ExecuteAsync(null);
            await DisplayAlert(
                "Thành công",
                "Đã thêm nhân viên.",
                "Đóng");
        }
        else if (!_viewModel.HasLoaded)
        {
            await _viewModel.LoadCommand.ExecuteAsync(null);
        }
    }

    private async void OnEmployeeSelected(
        object? sender,
        SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault()
            is MobileEmployeeListItem item)
        {
            await Navigation.PushAsync(
                new EmployeeDetailsPage(item.Employee, _viewModel.HrService));
        }

        if (sender is CollectionView collectionView)
        {
            collectionView.SelectedItem = null;
        }
    }
}
