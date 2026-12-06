using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HrManagement.Application.Employees;
using HrManagement.Domain.Employees;
using HrManagement.Mobile.Services;

namespace HrManagement.Mobile.ViewModels;

public partial class EmployeesViewModel : ObservableObject
{
    private readonly IMobileHrService _hrService;

    [ObservableProperty]
    private string searchText = string.Empty;

    [ObservableProperty]
    private string? errorMessage;

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private bool hasLoaded;

    [ObservableProperty]
    private EmployeeStatusFilterOption? selectedStatusOption;

    [ObservableProperty]
    private bool requiresProfileCompletionOnly;

    public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);

    public IReadOnlyList<EmployeeStatusFilterOption> StatusOptions { get; } =
    [
        new("Tất cả trạng thái", null),
        new("Đang làm việc", EmployeeStatus.Active),
        new("Đang nghỉ", EmployeeStatus.OnLeave),
        new("Ngừng hoạt động", EmployeeStatus.Inactive)
    ];

    public ObservableCollection<MobileEmployeeListItem> Employees { get; } = [];
    public IMobileHrService HrService => _hrService;

    public EmployeesViewModel(IMobileHrService hrService)
    {
        _hrService = hrService;
        SelectedStatusOption = StatusOptions[0];
    }

    partial void OnErrorMessageChanged(string? value) =>
        OnPropertyChanged(nameof(HasError));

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
            IReadOnlyList<Employee> employees =
                await _hrService.GetEmployeesAsync(
                    new EmployeeFilter(
                        SearchText,
                        SelectedStatusOption?.Status));

            var items = await Task.WhenAll(
                employees.Select(async employee =>
                    new MobileEmployeeListItem(
                        employee,
                        await _hrService.EvaluateProfileCompletionAsync(employee))));

            Employees.Clear();

            foreach (MobileEmployeeListItem item in items)
            {
                if (!RequiresProfileCompletionOnly || item.RequiresProfileCompletion)
                {
                    Employees.Add(item);
                }
            }

            HasLoaded = true;
        }
        catch (Exception exception)
        {
            ErrorMessage =
                $"Không thể tải danh sách nhân viên: {exception.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task ClearFiltersAsync()
    {
        SearchText = string.Empty;
        SelectedStatusOption = StatusOptions[0];
        RequiresProfileCompletionOnly = false;
        await LoadAsync();
    }
}
