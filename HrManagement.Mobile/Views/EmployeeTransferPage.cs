using HrManagement.Application.Employees.OrganizationAssignments;
using HrManagement.Domain.Employees;
using HrManagement.Domain.Organization.Departments;
using HrManagement.Domain.Organization.Positions;
using HrManagement.Mobile.Services;

namespace HrManagement.Mobile.Views;

public sealed class EmployeeTransferPage : ContentPage
{
    private readonly IMobileHrService _hrService;
    private readonly Employee _employee;
    private readonly Picker _departmentPicker = new()
    {
        Title = "Chọn phòng ban",
        ItemDisplayBinding = new Binding(nameof(Department.Name))
    };
    private readonly Picker _positionPicker = new()
    {
        Title = "Chọn chức danh",
        ItemDisplayBinding = new Binding(nameof(Position.Name))
    };
    private readonly DatePicker _effectiveDatePicker = new()
    {
        Date = DateTime.Today
    };
    private readonly Label _errorLabel = new()
    {
        TextColor = Color.FromArgb("#B42318")
    };

    public EmployeeTransferPage(
        Employee employee,
        IMobileHrService hrService)
    {
        _employee = employee;
        _hrService = hrService;
        Title = "Điều chuyển nhân viên";
        BackgroundColor = Color.FromArgb("#F3F6F9");

        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Padding = new Thickness(20, 18),
                Spacing = 14,
                Children =
                {
                    new Label
                    {
                        Text = $"{employee.EmployeeCode} - {employee.FullName}",
                        FontSize = 20,
                        FontAttributes = FontAttributes.Bold,
                        TextColor = Color.FromArgb("#172B4D")
                    },
                    new Label
                    {
                        Text = $"Hiện tại: {employee.Department} / {employee.Position}",
                        TextColor = Color.FromArgb("#667085")
                    },
                    new Label
                    {
                        Text = "Phòng ban mới",
                        FontAttributes = FontAttributes.Bold,
                        TextColor = Color.FromArgb("#172B4D")
                    },
                    _departmentPicker,
                    new Label
                    {
                        Text = "Chức danh mới",
                        FontAttributes = FontAttributes.Bold,
                        TextColor = Color.FromArgb("#172B4D")
                    },
                    _positionPicker,
                    new Label
                    {
                        Text = "Ngày hiệu lực",
                        FontAttributes = FontAttributes.Bold,
                        TextColor = Color.FromArgb("#172B4D")
                    },
                    _effectiveDatePicker,
                    _errorLabel,
                    new Button
                    {
                        Text = "Lưu điều chuyển",
                        BackgroundColor = Color.FromArgb("#123A5A"),
                        TextColor = Colors.White,
                        Command = new Command(async () => await SaveAsync())
                    },
                    new Button
                    {
                        Text = "Hủy",
                        BackgroundColor = Color.FromArgb("#E8EEF4"),
                        TextColor = Color.FromArgb("#123A5A"),
                        Command = new Command(async () => await Navigation.PopModalAsync())
                    }
                }
            }
        };
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try
        {
            IReadOnlyList<Department> departments =
                await _hrService.GetDepartmentsAsync();
            IReadOnlyList<Position> positions =
                await _hrService.GetPositionsAsync();

            _departmentPicker.ItemsSource = departments
                .Where(department => department.IsActive)
                .OrderBy(department => department.Name)
                .ToList();
            _positionPicker.ItemsSource = positions
                .Where(position => position.IsActive)
                .OrderBy(position => position.Name)
                .ToList();
            _departmentPicker.SelectedItem = departments.FirstOrDefault(
                department => department.Id == _employee.DepartmentId);
            _positionPicker.SelectedItem = positions.FirstOrDefault(
                position => position.Id == _employee.PositionId);
        }
        catch (Exception exception)
        {
            _errorLabel.Text =
                $"Không thể tải phòng ban và chức danh: {exception.Message}";
        }
    }

    private async Task SaveAsync()
    {
        if (_departmentPicker.SelectedItem is not Department department
            || _positionPicker.SelectedItem is not Position position)
        {
            _errorLabel.Text = "Vui lòng chọn phòng ban và chức danh.";
            return;
        }

        try
        {
            TransferEmployeeOrganizationResult result =
                await _hrService.TransferEmployeeAsync(
                    new TransferEmployeeOrganizationRequest(
                        _employee.Id,
                        department.Id,
                        position.Id,
                        DateOnly.FromDateTime(_effectiveDatePicker.Date)));
            if (!result.IsSuccessful)
            {
                _errorLabel.Text =
                    result.ErrorMessage ?? "Không thể điều chuyển nhân viên.";
                return;
            }

            await Navigation.PopModalAsync();
        }
        catch (Exception exception)
        {
            _errorLabel.Text = $"Không thể điều chuyển nhân viên: {exception.Message}";
        }
    }
}
