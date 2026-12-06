using HrManagement.Application.Employees;
using HrManagement.Application.Employees.EmploymentHistories;
using HrManagement.Application.Employees.OrganizationAssignments;
using HrManagement.Application.Employees.Profiles.Completion;
using HrManagement.Domain.Employees;
using HrManagement.Mobile.Services;
using Microsoft.Maui.Controls.Shapes;

namespace HrManagement.Mobile.Views;

public sealed class EmployeeDetailsPage : ContentPage
{
    private readonly IMobileHrService _hrService;
    private Employee _employee;
    private readonly VerticalStackLayout _details = new()
    {
        Padding = new Thickness(20, 18),
        Spacing = 14
    };

    public EmployeeDetailsPage(
        Employee employee,
        IMobileHrService hrService)
    {
        _employee = employee;
        _hrService = hrService;
        Title = "Hồ sơ nhân viên";
        BackgroundColor = Color.FromArgb("#F3F6F9");
        Content = new ScrollView { Content = _details };
        BuildDetails();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await RefreshEmployeeAsync();
    }

    private void BuildDetails()
    {
        _details.Children.Clear();
        _details.Children.Add(
            new Label
            {
                Text = _employee.FullName,
                FontSize = 25,
                FontAttributes = FontAttributes.Bold,
                TextColor = Color.FromArgb("#172B4D")
            });
        _details.Children.Add(
            new Label
            {
                Text = $"{_employee.EmployeeCode}  ·  {GetStatusLabel(_employee.Status)}",
                FontSize = 15,
                TextColor = Color.FromArgb("#667085")
            });
        AddAction("Sửa thông tin", EditEmployeeAsync);
        if (_employee.Status != EmployeeStatus.Inactive)
        {
            AddAction("Điều chuyển phòng ban / chức danh", TransferEmployeeAsync);
            AddAction("Ngừng hoạt động", DeactivateEmployeeAsync);
        }
        if (_employee.Status == EmployeeStatus.Inactive
            && _employee.TerminationDate.HasValue)
        {
            AddAction("Hủy ngừng hoạt động", CancelDeactivationAsync);
            AddAction("Tái tuyển dụng", RehireEmployeeAsync);
        }
        AddAction("Lịch sử làm việc", ShowEmploymentHistoryAsync);
        AddAction("Lịch sử phân công", ShowOrganizationHistoryAsync);
        AddAction("Quản lý hồ sơ chi tiết", EditProfileDetailsAsync);
        AddAction("Đánh giá hồ sơ", ShowProfileCompletionAsync);

        AddDetail("Phòng ban", _employee.Department);
        AddDetail("Chức danh", _employee.Position);
        AddDetail("Email", _employee.Email);
        AddDetail("Số điện thoại", _employee.PhoneNumber);
        AddDetail(
            "Ngày sinh",
            _employee.DateOfBirth?.ToString("dd/MM/yyyy"));
        AddDetail("Ngày vào làm", _employee.HireDate.ToString("dd/MM/yyyy"));
        AddDetail(
            "Ngày nghỉ việc",
            _employee.TerminationDate?.ToString("dd/MM/yyyy"));
    }

    private void AddAction(string text, Func<Task> action)
    {
        _details.Children.Add(
            new Button
            {
                Text = text,
                BackgroundColor = Color.FromArgb("#123A5A"),
                TextColor = Colors.White,
                Command = new Command(async () => await action())
            });
    }

    private async Task EditEmployeeAsync()
    {
        await Navigation.PushModalAsync(
            new EmployeeFormPage(_hrService, _employee));
        await RefreshEmployeeAsync();
    }

    private async Task TransferEmployeeAsync()
    {
        await Navigation.PushModalAsync(
            new EmployeeTransferPage(_employee, _hrService));
        await RefreshEmployeeAsync();
    }

    private async Task EditProfileDetailsAsync()
    {
        await Navigation.PushModalAsync(
            new EmployeeProfilePage(_employee, _hrService));
        await RefreshEmployeeAsync();
    }

    private async Task DeactivateEmployeeAsync()
    {
        DateOnly? selectedDate = await SelectDateAsync(
            "Ngày nghỉ việc",
            "Chọn ngày nhân viên ngừng hoạt động.");
        if (!selectedDate.HasValue)
        {
            return;
        }

        DateOnly date = selectedDate.Value;
        bool confirmed = await DisplayAlert(
            "Xác nhận ngừng hoạt động",
            $"Ngừng hoạt động nhân viên từ ngày {date:dd/MM/yyyy}?",
            "Xác nhận",
            "Hủy");
        if (!confirmed)
        {
            return;
        }

        await RunEmployeeActionAsync(
            async () =>
            {
                DeactivateEmployeeResult result =
                    await _hrService.DeactivateEmployeeAsync(_employee.Id, date);
                return (result.IsSuccessful, result.ErrorMessage);
            });
    }

    private async Task CancelDeactivationAsync()
    {
        string? choice = await DisplayActionSheet(
            "Khôi phục trạng thái",
            "Hủy",
            null,
            "Đang làm việc",
            "Đang nghỉ");
        EmployeeStatus? status = choice switch
        {
            "Đang làm việc" => EmployeeStatus.Active,
            "Đang nghỉ" => EmployeeStatus.OnLeave,
            _ => null
        };
        if (!status.HasValue)
        {
            return;
        }

        await RunEmployeeActionAsync(
            async () =>
            {
                CancelEmployeeDeactivationResult result =
                    await _hrService.CancelDeactivationAsync(
                        _employee.Id,
                        status.Value);
                return (result.IsSuccessful, result.ErrorMessage);
            });
    }

    private async Task RehireEmployeeAsync()
    {
        DateOnly? selectedDate = await SelectDateAsync(
            "Ngày tái tuyển dụng",
            "Chọn ngày nhân viên bắt đầu làm việc trở lại.");
        if (!selectedDate.HasValue)
        {
            return;
        }
        DateOnly date = selectedDate.Value;

        string? choice = await DisplayActionSheet(
            "Trạng thái khi tái tuyển dụng",
            "Hủy",
            null,
            "Đang làm việc",
            "Đang nghỉ");
        EmployeeStatus? status = choice switch
        {
            "Đang làm việc" => EmployeeStatus.Active,
            "Đang nghỉ" => EmployeeStatus.OnLeave,
            _ => null
        };
        if (!status.HasValue)
        {
            return;
        }

        await RunEmployeeActionAsync(
            async () =>
            {
                RehireEmployeeResult result =
                    await _hrService.RehireEmployeeAsync(
                        _employee.Id,
                        date,
                        status.Value);
                return (result.IsSuccessful, result.ErrorMessage);
            });
    }

    private async Task<DateOnly?> SelectDateAsync(
        string title,
        string description)
    {
        var datePicker = new DatePicker
        {
            Date = DateTime.Today,
            Format = "dd/MM/yyyy",
            HorizontalOptions = LayoutOptions.Fill
        };
        var result = new TaskCompletionSource<DateOnly?>(
            TaskCreationOptions.RunContinuationsAsynchronously);
        var pickerPage = new ContentPage
        {
            Title = title,
            BackgroundColor = Color.FromArgb("#F3F6F9")
        };
        pickerPage.Content = new VerticalStackLayout
        {
            Padding = new Thickness(24),
            Spacing = 18,
            VerticalOptions = LayoutOptions.Center,
            Children =
            {
                new Label
                {
                    Text = title,
                    FontSize = 22,
                    FontAttributes = FontAttributes.Bold,
                    TextColor = Color.FromArgb("#172B4D")
                },
                new Label
                {
                    Text = description,
                    TextColor = Color.FromArgb("#667085")
                },
                datePicker,
                new Button
                {
                    Text = "Tiếp tục",
                    BackgroundColor = Color.FromArgb("#123A5A"),
                    TextColor = Colors.White,
                    Command = new Command(async () =>
                    {
                        result.TrySetResult(
                            DateOnly.FromDateTime(datePicker.Date));
                        await pickerPageNavigationPopAsync();
                    })
                },
                new Button
                {
                    Text = "Hủy",
                    BackgroundColor = Color.FromArgb("#E8EEF4"),
                    TextColor = Color.FromArgb("#123A5A"),
                    Command = new Command(async () =>
                    {
                        result.TrySetResult(null);
                        await pickerPageNavigationPopAsync();
                    })
                }
            }
        };
        pickerPage.Disappearing += (_, _) => result.TrySetResult(null);
        await Navigation.PushModalAsync(pickerPage);
        return await result.Task;

        Task pickerPageNavigationPopAsync() =>
            pickerPage.Navigation.PopModalAsync();
    }

    private async Task ShowEmploymentHistoryAsync()
    {
        try
        {
            EmployeeEmploymentHistoryDetails history =
                await _hrService.GetEmploymentHistoryAsync(_employee.Id);
            string text = history.Periods.Count == 0
                ? "Chưa có lịch sử làm việc."
                : string.Join(
                    Environment.NewLine,
                    history.Periods.Select(period =>
                        $"Giai đoạn {period.SequenceNumber}: "
                        + $"{period.StartDate:dd/MM/yyyy} - "
                        + $"{(period.EndDate?.ToString("dd/MM/yyyy") ?? "Hiện tại")}"));
            await DisplayAlert("Lịch sử làm việc", text, "Đóng");
        }
        catch (Exception exception)
        {
            await DisplayAlert(
                "Lỗi",
                $"Không thể tải lịch sử làm việc: {exception.Message}",
                "Đóng");
        }
    }

    private async Task ShowOrganizationHistoryAsync()
    {
        try
        {
            EmployeeOrganizationAssignmentHistoryDetails history =
                await _hrService.GetOrganizationHistoryAsync(_employee.Id);
            string text = history.Assignments.Count == 0
                ? "Chưa có lịch sử phân công."
                : string.Join(
                    Environment.NewLine + Environment.NewLine,
                    history.Assignments.Select(assignment =>
                        $"{assignment.DepartmentName} / {assignment.PositionName}"
                        + $"{Environment.NewLine}{assignment.StartDate:dd/MM/yyyy} - "
                        + $"{(assignment.EndDate?.ToString("dd/MM/yyyy") ?? "Hiện tại")}"));
            await DisplayAlert("Lịch sử phân công", text, "Đóng");
        }
        catch (Exception exception)
        {
            await DisplayAlert(
                "Lỗi",
                $"Không thể tải lịch sử phân công: {exception.Message}",
                "Đóng");
        }
    }

    private async Task ShowProfileCompletionAsync()
    {
        try
        {
            EmployeeProfileCompletionResult result =
                await _hrService.EvaluateProfileCompletionAsync(_employee);
            string text = result.IsComplete
                ? "Hồ sơ nhân viên đã đầy đủ."
                : string.Join(
                    Environment.NewLine,
                    result.MissingRequirements.Select(GetRequirementLabel));
            await DisplayAlert("Tình trạng hồ sơ", text, "Đóng");
        }
        catch (Exception exception)
        {
            await DisplayAlert(
                "Lỗi",
                $"Không thể đánh giá hồ sơ: {exception.Message}",
                "Đóng");
        }
    }

    private async Task RunEmployeeActionAsync(
        Func<Task<(bool IsSuccessful, string? ErrorMessage)>> action)
    {
        try
        {
            (bool isSuccessful, string? errorMessage) = await action();
            if (!isSuccessful)
            {
                await DisplayAlert(
                    "Không thể thực hiện",
                    errorMessage ?? "Thao tác không thành công.",
                    "Đóng");
                return;
            }

            await RefreshEmployeeAsync();
        }
        catch (Exception exception)
        {
            await DisplayAlert(
                "Lỗi",
                $"Không thể hoàn tất thao tác: {exception.Message}",
                "Đóng");
        }
    }

    private async Task RefreshEmployeeAsync()
    {
        try
        {
            IReadOnlyList<Employee> employees =
                await _hrService.GetEmployeesAsync(
                    new EmployeeFilter(SearchText: _employee.EmployeeCode));
            Employee? refreshed =
                employees.FirstOrDefault(employee => employee.Id == _employee.Id);
            if (refreshed is not null)
            {
                _employee = refreshed;
                BuildDetails();
            }
        }
        catch (Exception exception)
        {
            await DisplayAlert(
                "Lỗi",
                $"Không thể tải lại hồ sơ: {exception.Message}",
                "Đóng");
        }
    }

    private void AddDetail(string title, string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return;
        }

        _details.Children.Add(
            new Border
            {
                Padding = new Thickness(14, 12),
                BackgroundColor = Colors.White,
                Stroke = Color.FromArgb("#E4EAF0"),
                StrokeShape = new RoundRectangle { CornerRadius = 12 },
                Content = new VerticalStackLayout
                {
                    Spacing = 4,
                    Children =
                    {
                        new Label
                        {
                            Text = title,
                            FontSize = 12,
                            TextColor = Color.FromArgb("#667085")
                        },
                        new Label
                        {
                            Text = value,
                            FontSize = 16,
                            TextColor = Color.FromArgb("#172B4D")
                        }
                    }
                }
            });
    }

    private static string GetStatusLabel(EmployeeStatus status) =>
        status switch
        {
            EmployeeStatus.Active => "Đang làm việc",
            EmployeeStatus.OnLeave => "Đang nghỉ",
            EmployeeStatus.Inactive => "Ngừng hoạt động",
            _ => "Không xác định"
        };

    private static string GetRequirementLabel(
        EmployeeProfileRequirement requirement) =>
        requirement switch
        {
            EmployeeProfileRequirement.Email => "Email",
            EmployeeProfileRequirement.PhoneNumber => "Số điện thoại",
            EmployeeProfileRequirement.DateOfBirth => "Ngày sinh",
            EmployeeProfileRequirement.Gender => "Giới tính",
            EmployeeProfileRequirement.Nationality => "Quốc tịch",
            EmployeeProfileRequirement.PlaceOfBirth => "Nơi sinh",
            EmployeeProfileRequirement.PermanentAddress => "Địa chỉ thường trú",
            EmployeeProfileRequirement.EmergencyContact => "Liên hệ khẩn cấp",
            EmployeeProfileRequirement.IdentificationRecord => "Giấy tờ định danh",
            _ => requirement.ToString()
        };
}
