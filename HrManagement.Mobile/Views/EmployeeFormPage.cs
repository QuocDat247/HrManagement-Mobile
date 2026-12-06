using HrManagement.Application.Employees;
using HrManagement.Domain.Employees;
using HrManagement.Domain.Organization.Departments;
using HrManagement.Domain.Organization.Positions;
using HrManagement.Mobile.Services;

namespace HrManagement.Mobile.Views;

public sealed class EmployeeFormPage : ContentPage
{
    private readonly IMobileHrService _hrService;
    private readonly Employee? _employee;
    private readonly VerticalStackLayout _formContent = new()
    {
        Padding = new Thickness(20, 18),
        Spacing = 12
    };
    private readonly Entry _codeEntry = CreateEntry("Mã nhân viên");
    private readonly Entry _nameEntry = CreateEntry("Họ và tên");
    private readonly Entry _emailEntry = CreateEntry("Email");
    private readonly Entry _phoneEntry = CreateEntry("Số điện thoại");
    private readonly DatePicker _birthDatePicker = new();
    private readonly Switch _hasBirthDateSwitch = new();
    private readonly DatePicker _hireDatePicker = new()
    {
        Date = DateTime.Today,
        MaximumDate = DateTime.Today
    };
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
    private readonly Picker _statusPicker = new()
    {
        Title = "Chọn trạng thái",
        ItemDisplayBinding = new Binding(nameof(EmployeeStatusOption.Label))
    };
    private readonly Label _errorLabel = new()
    {
        TextColor = Color.FromArgb("#B42318"),
        LineBreakMode = LineBreakMode.WordWrap
    };
    private readonly ActivityIndicator _activityIndicator = new()
    {
        Color = Color.FromArgb("#123A5A"),
        IsVisible = false
    };

    public EmployeeFormPage(
        IMobileHrService hrService,
        Employee? employee = null)
    {
        _hrService = hrService;
        _employee = employee;
        Title = employee is null ? "Thêm nhân viên" : "Sửa nhân viên";
        BackgroundColor = Color.FromArgb("#F3F6F9");

        var statusOptions = employee?.Status == EmployeeStatus.Inactive
            ? new[]
            {
                new EmployeeStatusOption("Ngừng hoạt động", EmployeeStatus.Inactive)
            }
            : new[]
            {
                new EmployeeStatusOption("Đang làm việc", EmployeeStatus.Active),
                new EmployeeStatusOption("Đang nghỉ", EmployeeStatus.OnLeave)
            };
        _statusPicker.ItemsSource = statusOptions;

        void Add(View view) => _formContent.Children.Add(view);
        Add(CreateLabel("Mã nhân viên"));
        Add(_codeEntry);
        Add(CreateLabel("Họ và tên"));
        Add(_nameEntry);
        Add(CreateLabel("Email"));
        Add(_emailEntry);
        Add(CreateLabel("Số điện thoại"));
        Add(_phoneEntry);
        Add(
            new HorizontalStackLayout
            {
                Spacing = 10,
                Children =
                {
                    _hasBirthDateSwitch,
                    new Label
                    {
                        Text = "Có ngày sinh",
                        VerticalTextAlignment = TextAlignment.Center,
                        TextColor = Color.FromArgb("#172B4D")
                    }
                }
            });
        Add(_birthDatePicker);
        Add(CreateLabel("Ngày vào làm"));
        Add(_hireDatePicker);
        Add(CreateLabel("Phòng ban"));
        Add(_departmentPicker);
        Add(CreateLabel("Chức danh"));
        Add(_positionPicker);
        Add(CreateLabel("Trạng thái"));
        Add(_statusPicker);
        Add(_errorLabel);
        Add(_activityIndicator);
        Add(
            new Button
            {
                Text = employee is null ? "Tạo nhân viên" : "Lưu thay đổi",
                BackgroundColor = Color.FromArgb("#123A5A"),
                TextColor = Colors.White,
                Command = new Command(async () => await SaveAsync())
            });
        Add(
            new Button
            {
                Text = "Hủy",
                BackgroundColor = Color.FromArgb("#E8EEF4"),
                TextColor = Color.FromArgb("#123A5A"),
                Command = new Command(async () => await Navigation.PopModalAsync())
            });
        _hasBirthDateSwitch.Toggled += (_, args) =>
            _birthDatePicker.IsEnabled = args.Value;
        Content = new ScrollView { Content = _formContent };

        if (employee is not null)
        {
            _codeEntry.Text = employee.EmployeeCode;
            _nameEntry.Text = employee.FullName;
            _emailEntry.Text = employee.Email;
            _phoneEntry.Text = employee.PhoneNumber;
            _hasBirthDateSwitch.IsToggled = employee.DateOfBirth.HasValue;
            _birthDatePicker.Date =
                employee.DateOfBirth?.ToDateTime(TimeOnly.MinValue)
                ?? DateTime.Today.AddYears(-18);
            _hireDatePicker.Date =
                employee.HireDate.ToDateTime(TimeOnly.MinValue);
            _statusPicker.SelectedItem =
                statusOptions.First(option => option.Status == employee.Status);
        }
        else
        {
            _hasBirthDateSwitch.IsToggled = false;
            _birthDatePicker.IsEnabled = false;
            _birthDatePicker.Date = DateTime.Today.AddYears(-18);
            _statusPicker.SelectedIndex = 0;
        }
    }

    public bool WasSaved { get; private set; }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadOrganizationOptionsAsync();
    }

    private async Task LoadOrganizationOptionsAsync()
    {
        SetBusy(true);
        try
        {
            IReadOnlyList<Department> departments =
                await _hrService.GetDepartmentsAsync();
            IReadOnlyList<Position> positions =
                await _hrService.GetPositionsAsync();

            _departmentPicker.ItemsSource = departments
                .Where(department =>
                    department.IsActive
                    || department.Id == _employee?.DepartmentId)
                .OrderBy(department => department.Name)
                .ToList();
            _positionPicker.ItemsSource = positions
                .Where(position =>
                    position.IsActive
                    || position.Id == _employee?.PositionId)
                .OrderBy(position => position.Name)
                .ToList();

            if (_employee is not null)
            {
                _departmentPicker.SelectedItem =
                    departments.FirstOrDefault(
                        department => department.Id == _employee.DepartmentId);
                _positionPicker.SelectedItem =
                    positions.FirstOrDefault(
                        position => position.Id == _employee.PositionId);
            }
        }
        catch (Exception exception)
        {
            _errorLabel.Text =
                $"Không thể tải phòng ban và chức danh: {exception.Message}";
        }
        finally
        {
            SetBusy(false);
        }
    }

    private async Task SaveAsync()
    {
        if (!_formContent.IsEnabled)
        {
            return;
        }

        if (_departmentPicker.SelectedItem is not Department department)
        {
            _errorLabel.Text = "Vui lòng chọn phòng ban.";
            return;
        }

        if (_positionPicker.SelectedItem is not Position position)
        {
            _errorLabel.Text = "Vui lòng chọn chức danh.";
            return;
        }

        if (_statusPicker.SelectedItem is not EmployeeStatusOption status)
        {
            _errorLabel.Text = "Vui lòng chọn trạng thái.";
            return;
        }

        _errorLabel.Text = null;
        SetBusy(true);
        try
        {
            DateOnly? birthDate = _hasBirthDateSwitch.IsToggled
                ? DateOnly.FromDateTime(_birthDatePicker.Date)
                : null;
            DateOnly hireDate = DateOnly.FromDateTime(_hireDatePicker.Date);

            if (_employee is null)
            {
                CreateEmployeeResult result =
                    await _hrService.CreateEmployeeAsync(
                        new CreateEmployeeRequest(
                            _codeEntry.Text ?? string.Empty,
                            _nameEntry.Text ?? string.Empty,
                            _emailEntry.Text,
                            _phoneEntry.Text,
                            birthDate,
                            hireDate,
                            department.Id,
                            position.Id,
                            status.Status));

                if (!result.IsSuccessful)
                {
                    _errorLabel.Text =
                        result.ErrorMessage ?? "Không thể thêm nhân viên.";
                    return;
                }
            }
            else
            {
                UpdateEmployeeResult result =
                    await _hrService.UpdateEmployeeAsync(
                        new UpdateEmployeeRequest(
                            _employee.Id,
                            _codeEntry.Text ?? string.Empty,
                            _nameEntry.Text ?? string.Empty,
                            _emailEntry.Text,
                            _phoneEntry.Text,
                            birthDate,
                            hireDate,
                            department.Id,
                            position.Id,
                            status.Status));

                if (!result.IsSuccessful)
                {
                    _errorLabel.Text =
                        result.ErrorMessage ?? "Không thể cập nhật nhân viên.";
                    return;
                }
            }

            WasSaved = true;
            await Navigation.PopModalAsync();
        }
        catch (Exception exception)
        {
            _errorLabel.Text = $"Không thể lưu nhân viên: {exception.Message}";
        }
        finally
        {
            SetBusy(false);
        }
    }

    private void SetBusy(bool isBusy)
    {
        _activityIndicator.IsVisible = isBusy;
        _activityIndicator.IsRunning = isBusy;
        _formContent.IsEnabled = !isBusy;
    }

    private static Entry CreateEntry(string placeholder) =>
        new()
        {
            Placeholder = placeholder,
            ClearButtonVisibility = ClearButtonVisibility.WhileEditing
        };

    private static Label CreateLabel(string text) =>
        new()
        {
            Text = text,
            FontAttributes = FontAttributes.Bold,
            TextColor = Color.FromArgb("#172B4D")
        };

    private sealed record EmployeeStatusOption(
        string Label,
        EmployeeStatus Status);
}
