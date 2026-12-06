using HrManagement.Application.Employees.Profiles;
using HrManagement.Domain.Employees;
using HrManagement.Domain.Employees.Profiles;
using HrManagement.Mobile.Services;

namespace HrManagement.Mobile.Views;

public sealed class EmployeeProfilePage : ContentPage
{
    private readonly Employee _employee;
    private readonly IMobileHrService _hrService;
    private readonly Picker _sectionPicker = new();
    private readonly VerticalStackLayout _sectionContent = new()
    {
        Padding = new Thickness(18),
        Spacing = 12
    };
    private bool _isBusy;
    private readonly ActivityIndicator _busyIndicator = new()
    {
        Color = Color.FromArgb("#123A5A"),
        IsVisible = false
    };
    private readonly Label _errorLabel = new()
    {
        TextColor = Color.FromArgb("#B42318"),
        LineBreakMode = LineBreakMode.WordWrap
    };

    private readonly Entry _preferredName = Entry("Tên gọi ưu tiên");
    private readonly Picker _gender = Picker("Giới tính");
    private readonly Entry _nationality = Entry("Quốc tịch");
    private readonly Entry _placeOfBirth = Entry("Nơi sinh");

    private readonly Picker _addressType = Picker("Loại địa chỉ");
    private readonly Entry _addressLine = Entry("Địa chỉ");
    private readonly Entry _ward = Entry("Phường / xã");
    private readonly Entry _district = Entry("Quận / huyện");
    private readonly Entry _province = Entry("Tỉnh / thành phố");
    private readonly Entry _country = Entry("Quốc gia");
    private readonly Entry _postalCode = Entry("Mã bưu chính");

    private readonly Picker _contactPicker = Picker("Chọn liên hệ");
    private readonly Entry _contactName = Entry("Họ tên");
    private readonly Entry _contactRelationship = Entry("Mối quan hệ");
    private readonly Entry _contactPhone = Entry("Số điện thoại");
    private readonly Entry _contactEmail = Entry("Email");
    private readonly Switch _contactPrimary = new();

    private readonly Picker _recordPicker = Picker("Chọn giấy tờ");
    private readonly Picker _recordType = Picker("Loại giấy tờ");
    private readonly Entry _documentNumber = Entry("Số giấy tờ");
    private readonly DatePicker _issueDate = new();
    private readonly Switch _hasIssueDate = new();
    private readonly DatePicker _expiryDate = new();
    private readonly Switch _hasExpiryDate = new();
    private readonly Entry _issuingAuthority = Entry("Cơ quan cấp");
    private readonly Entry _placeOfIssue = Entry("Nơi cấp");
    private readonly Entry _issuingCountry = Entry("Quốc gia cấp");

    private EmployeeAddressBookDetails? _addresses;
    private Guid? _editingContactId;
    private Guid? _editingRecordId;

    private static readonly EmployeeGenderOption[] GenderOptions =
    [
        new("Nam", EmployeeGender.Male),
        new("Nữ", EmployeeGender.Female),
        new("Khác", EmployeeGender.Other)
    ];

    private static readonly IdentificationTypeOption[] IdentificationTypes =
    [
        new("CCCD/CMND", EmployeeIdentificationType.NationalId),
        new("Hộ chiếu", EmployeeIdentificationType.Passport),
        new("Khác", EmployeeIdentificationType.Other)
    ];

    public EmployeeProfilePage(
        Employee employee,
        IMobileHrService hrService)
    {
        _employee = employee;
        _hrService = hrService;
        Title = "Hồ sơ nhân viên";
        BackgroundColor = Color.FromArgb("#F3F6F9");

        _sectionPicker.ItemsSource = new[]
        {
            "Thông tin cá nhân",
            "Địa chỉ",
            "Liên hệ khẩn cấp",
            "Giấy tờ định danh"
        };
        _sectionPicker.SelectedIndex = 0;
        _sectionPicker.SelectedIndexChanged += (_, _) => RenderSection();
        _addressType.ItemsSource = new[] { "Thường trú", "Hiện tại" };
        _addressType.SelectedIndex = 0;
        _addressType.SelectedIndexChanged += (_, _) => LoadAddressFields();
        _gender.ItemsSource = GenderOptions;
        _gender.ItemDisplayBinding = new Binding(nameof(EmployeeGenderOption.Label));
        _recordType.ItemsSource = IdentificationTypes;
        _recordType.ItemDisplayBinding =
            new Binding(nameof(IdentificationTypeOption.Label));
        _recordType.SelectedIndex = 0;
        _recordPicker.SelectedIndexChanged += (_, _) => LoadSelectedRecord();
        _contactPicker.SelectedIndexChanged += (_, _) => LoadSelectedContact();
        _hasIssueDate.Toggled += (_, args) => _issueDate.IsEnabled = args.Value;
        _hasExpiryDate.Toggled += (_, args) => _expiryDate.IsEnabled = args.Value;

        var header = new VerticalStackLayout
        {
            Padding = new Thickness(18, 12),
            Spacing = 5,
            Children =
            {
                new Label
                {
                    Text = _employee.FullName,
                    FontSize = 21,
                    FontAttributes = FontAttributes.Bold,
                    TextColor = Color.FromArgb("#172B4D")
                },
                new Label
                {
                    Text = $"{_employee.EmployeeCode} · {_employee.Department} · {_employee.Position}",
                    FontSize = 13,
                    TextColor = Color.FromArgb("#667085")
                }
            }
        };
        var toolbar = new VerticalStackLayout
        {
            Padding = new Thickness(18, 4),
            Spacing = 8,
            Children = { _sectionPicker, _errorLabel, _busyIndicator }
        };
        var grid = new Grid
        {
            RowDefinitions =
            {
                new RowDefinition(GridLength.Auto),
                new RowDefinition(GridLength.Auto),
                new RowDefinition(GridLength.Star)
            }
        };
        grid.Add(header);
        grid.Add(toolbar);
        Grid.SetRow(toolbar, 1);
        var scrollView = new ScrollView { Content = _sectionContent };
        Grid.SetRow(scrollView, 2);
        grid.Add(scrollView);
        Content = grid;
        RenderSection();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadAllAsync();
    }

    private async Task LoadAllAsync()
    {
        SetBusy(true);
        _errorLabel.Text = null;
        try
        {
            Task<EmployeePersonalProfileDetails> personalTask =
                _hrService.GetPersonalProfileAsync(_employee.Id);
            Task<EmployeeAddressBookDetails> addressTask =
                _hrService.GetAddressesAsync(_employee.Id);
            Task<IReadOnlyList<EmployeeEmergencyContactDetails>> contactsTask =
                _hrService.GetEmergencyContactsAsync(_employee.Id);
            Task<IReadOnlyList<EmployeeIdentificationRecordDetails>> recordsTask =
                _hrService.GetIdentificationRecordsAsync(_employee.Id);

            await Task.WhenAll(personalTask, addressTask, contactsTask, recordsTask);
            EmployeePersonalProfileDetails personal = await personalTask;
            _addresses = await addressTask;

            _preferredName.Text = personal.PreferredName;
            _gender.SelectedItem = GenderOptions.FirstOrDefault(
                option => option.Value == personal.Gender);
            _nationality.Text = personal.Nationality;
            _placeOfBirth.Text = personal.PlaceOfBirth;
            _contactPicker.ItemsSource = (await contactsTask).ToList();
            _recordPicker.ItemsSource = (await recordsTask).ToList();
            LoadAddressFields();
            LoadSelectedContact();
            LoadSelectedRecord();
            RenderSection();
        }
        catch (Exception exception)
        {
            _errorLabel.Text = $"Không thể tải đầy đủ hồ sơ: {exception.Message}";
        }
        finally
        {
            SetBusy(false);
        }
    }

    private void RenderSection()
    {
        _sectionContent.Children.Clear();
        switch (_sectionPicker.SelectedIndex)
        {
            case 0:
                AddField(_sectionContent, "Tên gọi ưu tiên", _preferredName);
                AddField(_sectionContent, "Giới tính", _gender);
                AddField(_sectionContent, "Quốc tịch", _nationality);
                AddField(_sectionContent, "Nơi sinh", _placeOfBirth);
                AddButton(_sectionContent, "Lưu thông tin cá nhân", SavePersonalAsync);
                break;
            case 1:
                AddField(_sectionContent, "Loại địa chỉ", _addressType);
                AddField(_sectionContent, "Địa chỉ", _addressLine);
                AddField(_sectionContent, "Phường / xã", _ward);
                AddField(_sectionContent, "Quận / huyện", _district);
                AddField(_sectionContent, "Tỉnh / thành phố", _province);
                AddField(_sectionContent, "Quốc gia", _country);
                AddField(_sectionContent, "Mã bưu chính", _postalCode);
                AddButton(_sectionContent, "Lưu địa chỉ", SaveAddressAsync);
                AddButton(_sectionContent, "Xóa địa chỉ này", DeleteAddressAsync);
                break;
            case 2:
                AddField(_sectionContent, "Liên hệ đã lưu", _contactPicker);
                AddButton(
                    _sectionContent,
                    "Thêm liên hệ mới",
                    () =>
                    {
                        StartNewContact();
                        return Task.CompletedTask;
                    });
                AddField(_sectionContent, "Họ tên", _contactName);
                AddField(_sectionContent, "Mối quan hệ", _contactRelationship);
                AddField(_sectionContent, "Số điện thoại", _contactPhone);
                AddField(_sectionContent, "Email", _contactEmail);
                AddSwitch(_sectionContent, "Liên hệ chính", _contactPrimary);
                AddButton(_sectionContent, "Lưu liên hệ", SaveContactAsync);
                AddButton(_sectionContent, "Xóa liên hệ", DeleteContactAsync);
                break;
            case 3:
                AddField(_sectionContent, "Giấy tờ đã lưu", _recordPicker);
                AddButton(
                    _sectionContent,
                    "Thêm giấy tờ mới",
                    () =>
                    {
                        StartNewRecord();
                        return Task.CompletedTask;
                    });
                AddField(_sectionContent, "Loại giấy tờ", _recordType);
                AddField(_sectionContent, "Số giấy tờ", _documentNumber);
                AddSwitch(_sectionContent, "Có ngày cấp", _hasIssueDate);
                AddField(_sectionContent, "Ngày cấp", _issueDate);
                AddSwitch(_sectionContent, "Có ngày hết hạn", _hasExpiryDate);
                AddField(_sectionContent, "Ngày hết hạn", _expiryDate);
                AddField(_sectionContent, "Cơ quan cấp", _issuingAuthority);
                AddField(_sectionContent, "Nơi cấp", _placeOfIssue);
                AddField(_sectionContent, "Quốc gia cấp", _issuingCountry);
                AddButton(_sectionContent, "Lưu giấy tờ", SaveRecordAsync);
                AddButton(_sectionContent, "Xóa giấy tờ", DeleteRecordAsync);
                break;
        }
    }

    private async Task SavePersonalAsync()
    {
        await RunProfileActionAsync(async () =>
        {
            SaveEmployeePersonalProfileResult result =
                await _hrService.SavePersonalProfileAsync(
                    new SaveEmployeePersonalProfileRequest(
                        _employee.Id,
                        _preferredName.Text,
                        (_gender.SelectedItem as EmployeeGenderOption)?.Value,
                        _nationality.Text,
                        _placeOfBirth.Text));
            return (result.IsSuccessful, result.ErrorMessage);
        });
    }

    private async Task SaveAddressAsync()
    {
        EmployeeAddressType type = SelectedAddressType;
        await RunProfileActionAsync(async () =>
        {
            EmployeeAddressOperationResult result =
                await _hrService.SaveAddressAsync(
                    new SaveEmployeeAddressRequest(
                        _employee.Id,
                        type,
                        _addressLine.Text ?? string.Empty,
                        _ward.Text,
                        _district.Text,
                        _province.Text,
                        string.IsNullOrWhiteSpace(_country.Text)
                            ? "Việt Nam"
                            : _country.Text,
                        _postalCode.Text));
            return (result.IsSuccessful, result.ErrorMessage);
        });
    }

    private async Task DeleteAddressAsync()
    {
        EmployeeAddressDetails? address = SelectedAddress;
        if (address is null)
        {
            _errorLabel.Text = "Không có địa chỉ để xóa.";
            return;
        }
        if (!await DisplayAlert("Xác nhận", "Xóa địa chỉ này?", "Xóa", "Hủy"))
        {
            return;
        }
        await RunProfileActionAsync(async () =>
        {
            EmployeeAddressOperationResult result =
                await _hrService.DeleteAddressAsync(_employee.Id, SelectedAddressType);
            return (result.IsSuccessful, result.ErrorMessage);
        }, LoadAllAsync);
    }

    private async Task SaveContactAsync()
    {
        await RunProfileActionAsync(async () =>
        {
            EmployeeEmergencyContactOperationResult result =
                await _hrService.SaveEmergencyContactAsync(
                    new SaveEmployeeEmergencyContactRequest(
                        _employee.Id,
                        _editingContactId,
                        _contactName.Text ?? string.Empty,
                        _contactRelationship.Text ?? string.Empty,
                        _contactPhone.Text ?? string.Empty,
                        _contactEmail.Text,
                        _contactPrimary.IsToggled));
            return (result.IsSuccessful, result.ErrorMessage);
        }, LoadAllAsync);
    }

    private async Task DeleteContactAsync()
    {
        if (!_editingContactId.HasValue)
        {
            _errorLabel.Text = "Chọn liên hệ cần xóa trước.";
            return;
        }
        if (!await DisplayAlert("Xác nhận", "Xóa liên hệ này?", "Xóa", "Hủy"))
        {
            return;
        }
        Guid contactId = _editingContactId.Value;
        await RunProfileActionAsync(async () =>
        {
            EmployeeEmergencyContactOperationResult result =
                await _hrService.DeleteEmergencyContactAsync(
                    _employee.Id,
                    contactId);
            return (result.IsSuccessful, result.ErrorMessage);
        }, LoadAllAsync);
    }

    private async Task SaveRecordAsync()
    {
        if (_recordType.SelectedItem is not IdentificationTypeOption selectedType)
        {
            _errorLabel.Text = "Chọn loại giấy tờ.";
            return;
        }
        await RunProfileActionAsync(async () =>
        {
            EmployeeIdentificationRecordOperationResult result =
                await _hrService.SaveIdentificationRecordAsync(
                    new SaveEmployeeIdentificationRecordRequest(
                        _employee.Id,
                        _editingRecordId,
                        selectedType.Value,
                        _documentNumber.Text ?? string.Empty,
                        _hasIssueDate.IsToggled
                            ? DateOnly.FromDateTime(_issueDate.Date)
                            : null,
                        _hasExpiryDate.IsToggled
                            ? DateOnly.FromDateTime(_expiryDate.Date)
                            : null,
                        _issuingAuthority.Text,
                        _placeOfIssue.Text,
                        _issuingCountry.Text));
            return (result.IsSuccessful, result.ErrorMessage);
        }, LoadAllAsync);
    }

    private async Task DeleteRecordAsync()
    {
        if (!_editingRecordId.HasValue)
        {
            _errorLabel.Text = "Chọn giấy tờ cần xóa trước.";
            return;
        }
        if (!await DisplayAlert("Xác nhận", "Xóa giấy tờ này?", "Xóa", "Hủy"))
        {
            return;
        }
        Guid recordId = _editingRecordId.Value;
        await RunProfileActionAsync(async () =>
        {
            EmployeeIdentificationRecordOperationResult result =
                await _hrService.DeleteIdentificationRecordAsync(
                    _employee.Id,
                    recordId);
            return (result.IsSuccessful, result.ErrorMessage);
        }, LoadAllAsync);
    }

    private async Task RunProfileActionAsync(
        Func<Task<(bool IsSuccessful, string? ErrorMessage)>> action,
        Func<Task>? afterSuccess = null)
    {
        if (_isBusy)
        {
            return;
        }

        SetBusy(true);
        _errorLabel.Text = null;
        try
        {
            (bool success, string? message) = await action();
            if (!success)
            {
                _errorLabel.Text = message ?? "Không thể lưu thay đổi.";
                return;
            }
            _errorLabel.Text = "Đã lưu thay đổi.";
            if (afterSuccess is not null)
            {
                await afterSuccess();
            }
        }
        catch (Exception exception)
        {
            _errorLabel.Text = $"Không thể lưu thay đổi: {exception.Message}";
        }
        finally
        {
            SetBusy(false);
        }
    }

    private void LoadAddressFields()
    {
        EmployeeAddressDetails? address = SelectedAddress;
        _addressLine.Text = address?.AddressLine;
        _ward.Text = address?.Ward;
        _district.Text = address?.District;
        _province.Text = address?.Province;
        _country.Text = address?.Country ?? "Việt Nam";
        _postalCode.Text = address?.PostalCode;
    }

    private void LoadSelectedContact()
    {
        var contact = (_contactPicker.SelectedItem
            as EmployeeEmergencyContactDetails);
        _editingContactId = contact?.Id;
        _contactName.Text = contact?.FullName;
        _contactRelationship.Text = contact?.Relationship;
        _contactPhone.Text = contact?.PhoneNumber;
        _contactEmail.Text = contact?.Email;
        _contactPrimary.IsToggled = contact?.IsPrimary ?? false;
    }

    private void LoadSelectedRecord()
    {
        var record = (_recordPicker.SelectedItem
            as EmployeeIdentificationRecordDetails);
        _editingRecordId = record?.Id;
        _recordType.SelectedItem = IdentificationTypes.FirstOrDefault(
            option => option.Value == record?.Type)
            ?? IdentificationTypes[0];
        _documentNumber.Text = record?.DocumentNumber;
        _hasIssueDate.IsToggled = record?.IssueDate.HasValue ?? false;
        _issueDate.IsEnabled = _hasIssueDate.IsToggled;
        _issueDate.Date = record?.IssueDate?.ToDateTime(TimeOnly.MinValue)
            ?? DateTime.Today;
        _hasExpiryDate.IsToggled = record?.ExpiryDate.HasValue ?? false;
        _expiryDate.IsEnabled = _hasExpiryDate.IsToggled;
        _expiryDate.Date = record?.ExpiryDate?.ToDateTime(TimeOnly.MinValue)
            ?? DateTime.Today;
        _issuingAuthority.Text = record?.IssuingAuthority;
        _placeOfIssue.Text = record?.PlaceOfIssue;
        _issuingCountry.Text = record?.IssuingCountry;
    }

    private void StartNewContact()
    {
        _contactPicker.SelectedItem = null;
        LoadSelectedContact();
        RenderSection();
    }

    private void StartNewRecord()
    {
        _recordPicker.SelectedItem = null;
        LoadSelectedRecord();
        RenderSection();
    }

    private EmployeeAddressType SelectedAddressType =>
        _addressType.SelectedIndex == 1
            ? EmployeeAddressType.Current
            : EmployeeAddressType.Permanent;

    private EmployeeAddressDetails? SelectedAddress =>
        _addressType.SelectedIndex == 1
            ? _addresses?.CurrentAddress
            : _addresses?.PermanentAddress;

    private void SetBusy(bool busy)
    {
        _isBusy = busy;
        _busyIndicator.IsRunning = busy;
        _busyIndicator.IsVisible = busy;
        _sectionContent.IsEnabled = !busy;
        _sectionPicker.IsEnabled = !busy;
    }

    private static void AddField(
        VerticalStackLayout layout,
        string title,
        View control)
    {
        layout.Children.Add(
            new Label
            {
                Text = title,
                FontAttributes = FontAttributes.Bold,
                TextColor = Color.FromArgb("#172B4D")
            });
        layout.Children.Add(control);
    }

    private static void AddSwitch(
        VerticalStackLayout layout,
        string title,
        Switch control)
    {
        layout.Children.Add(
            new HorizontalStackLayout
            {
                Spacing = 10,
                Children =
                {
                    control,
                    new Label
                    {
                        Text = title,
                        VerticalTextAlignment = TextAlignment.Center,
                        TextColor = Color.FromArgb("#172B4D")
                    }
                }
            });
    }

    private static void AddButton(
        VerticalStackLayout layout,
        string title,
        Func<Task> action)
    {
        layout.Children.Add(
            new Button
            {
                Text = title,
                BackgroundColor = Color.FromArgb("#123A5A"),
                TextColor = Colors.White,
                Command = new Command(async () => await action())
            });
    }

    private static Entry Entry(string placeholder) =>
        new()
        {
            Placeholder = placeholder,
            ClearButtonVisibility = ClearButtonVisibility.WhileEditing
        };

    private static Picker Picker(string title) =>
        new() { Title = title };

    private sealed record EmployeeGenderOption(
        string Label,
        EmployeeGender Value)
    {
        public override string ToString() => Label;
    }

    private sealed record IdentificationTypeOption(
        string Label,
        EmployeeIdentificationType Value)
    {
        public override string ToString() => Label;
    }
}
