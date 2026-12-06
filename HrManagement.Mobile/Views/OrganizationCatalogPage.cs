using System.Collections.ObjectModel;
using HrManagement.Application.Organization.Departments;
using HrManagement.Application.Organization.Positions;
using HrManagement.Domain.Organization.Departments;
using HrManagement.Domain.Organization.Positions;
using HrManagement.Mobile.Services;
using Microsoft.Maui.Controls.Shapes;

namespace HrManagement.Mobile.Views;

public enum OrganizationCatalogKind
{
    Departments,
    Positions
}

public sealed class OrganizationCatalogPage : ContentPage
{
    private readonly IMobileHrService _hrService;
    private readonly OrganizationCatalogKind _kind;
    private readonly ObservableCollection<CatalogItem> _items = [];
    private readonly ActivityIndicator _activityIndicator = new()
    {
        Color = Color.FromArgb("#123A5A")
    };
    private readonly Label _errorLabel = new()
    {
        TextColor = Color.FromArgb("#B42318"),
        LineBreakMode = LineBreakMode.WordWrap
    };
    private bool _isBusy;

    private string ItemName =>
        _kind == OrganizationCatalogKind.Departments
            ? "phòng ban"
            : "chức danh";

    public OrganizationCatalogPage(
        IMobileHrService hrService,
        OrganizationCatalogKind kind)
    {
        _hrService = hrService;
        _kind = kind;
        Title = kind == OrganizationCatalogKind.Departments
            ? "Phòng ban"
            : "Chức danh";
        BackgroundColor = Color.FromArgb("#F3F6F9");

        var collectionView = new CollectionView
        {
            ItemsSource = _items,
            SelectionMode = SelectionMode.None,
            EmptyView = new Label
            {
                Text = $"Chưa có {ItemName} nào.",
                HorizontalTextAlignment = TextAlignment.Center,
                VerticalTextAlignment = TextAlignment.Center,
                TextColor = Color.FromArgb("#667085")
            },
            ItemTemplate = new DataTemplate(CreateItemView)
        };

        var body = new Grid
        {
            RowDefinitions =
            {
                new RowDefinition(GridLength.Auto),
                new RowDefinition(GridLength.Auto),
                new RowDefinition(GridLength.Star)
            },
            Padding = new Thickness(18, 16),
            RowSpacing = 10
        };
        var header = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(GridLength.Auto)
            }
        };
        header.Add(
            new VerticalStackLayout
            {
                Spacing = 3,
                Children =
                {
                    new Label
                    {
                        Text = $"Quản lý {ItemName}",
                        FontSize = 21,
                        FontAttributes = FontAttributes.Bold,
                        TextColor = Color.FromArgb("#172B4D")
                    },
                    new Label
                    {
                        Text = $"Danh mục {ItemName} dùng khi quản lý nhân viên.",
                        FontSize = 13,
                        TextColor = Color.FromArgb("#667085")
                    }
                }
            });
        var addButton = new Button
        {
            Text = "+ Thêm",
            BackgroundColor = Color.FromArgb("#123A5A"),
            TextColor = Colors.White,
            Padding = new Thickness(14, 8),
            Command = new Command(async () => await AddAsync())
        };
        Grid.SetColumn(addButton, 1);
        header.Add(addButton);
        body.Add(header);
        body.Add(_errorLabel);
        Grid.SetRow(_errorLabel, 1);
        body.Add(collectionView);
        Grid.SetRow(collectionView, 2);

        var loadingOverlay = new Grid
        {
            IsVisible = false,
            BackgroundColor = Color.FromArgb("#CCF3F6F9"),
            InputTransparent = false,
            Children =
            {
                new Border
                {
                    Padding = 24,
                    HorizontalOptions = LayoutOptions.Center,
                    VerticalOptions = LayoutOptions.Center,
                    BackgroundColor = Colors.White,
                    Stroke = Color.FromArgb("#E4EAF0"),
                    StrokeShape = new RoundRectangle { CornerRadius = 18 },
                    Content = new VerticalStackLayout
                    {
                        Spacing = 12,
                        Children =
                        {
                            _activityIndicator,
                            new Label
                            {
                                Text = $"Đang tải {ItemName}...",
                                HorizontalTextAlignment = TextAlignment.Center,
                                TextColor = Color.FromArgb("#172B4D")
                            }
                        }
                    }
                }
            }
        };
        body.Add(loadingOverlay);
        Grid.SetRow(loadingOverlay, 2);
        Content = body;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadAsync();
    }

    private View CreateItemView()
    {
        var item = new Label
        {
            FontSize = 17,
            FontAttributes = FontAttributes.Bold,
            TextColor = Color.FromArgb("#172B4D")
        };
        item.SetBinding(Label.TextProperty, nameof(CatalogItem.Name));

        var code = new Label
        {
            FontSize = 13,
            TextColor = Color.FromArgb("#667085")
        };
        code.SetBinding(Label.TextProperty, nameof(CatalogItem.Code));

        var status = new Label
        {
            FontSize = 12,
            TextColor = Color.FromArgb("#667085")
        };
        status.SetBinding(Label.TextProperty, nameof(CatalogItem.StatusText));

        var editButton = new Button
        {
            Text = "Sửa",
            BackgroundColor = Color.FromArgb("#E8EEF4"),
            TextColor = Color.FromArgb("#123A5A"),
            Padding = new Thickness(12, 6)
        };
        editButton.Clicked += async (_, _) =>
        {
            if (editButton.BindingContext is CatalogItem selected)
            {
                await EditAsync(selected);
            }
        };

        var statusButton = new Button
        {
            Padding = new Thickness(12, 6)
        };
        statusButton.SetBinding(
            Button.TextProperty,
            new Binding(
                nameof(CatalogItem.IsActive),
                converter: new ActiveActionTextConverter()));
        statusButton.SetBinding(
            Button.BackgroundColorProperty,
            new Binding(
                nameof(CatalogItem.IsActive),
                converter: new ActiveActionColorConverter()));
        statusButton.SetBinding(
            Button.TextColorProperty,
            new Binding(
                nameof(CatalogItem.IsActive),
                converter: new ActiveActionTextColorConverter()));
        statusButton.Clicked += async (_, _) =>
        {
            if (statusButton.BindingContext is CatalogItem selected)
            {
                await ToggleActiveAsync(selected);
            }
        };

        var actions = new HorizontalStackLayout
        {
            Spacing = 8,
            Children = { editButton, statusButton }
        };
        var content = new VerticalStackLayout
        {
            Spacing = 6,
            Children = { item, code, status, actions }
        };
        return new Border
        {
            Margin = new Thickness(0, 0, 0, 10),
            Padding = 14,
            BackgroundColor = Colors.White,
            Stroke = Color.FromArgb("#E4EAF0"),
            StrokeShape = new RoundRectangle { CornerRadius = 14 },
            Content = content
        };
    }

    private async Task LoadAsync()
    {
        if (_isBusy)
        {
            return;
        }

        SetBusy(true);
        _errorLabel.Text = null;
        try
        {
            _items.Clear();
            if (_kind == OrganizationCatalogKind.Departments)
            {
                IReadOnlyList<Department> departments =
                    await _hrService.GetDepartmentsAsync();
                foreach (Department department in departments)
                {
                    _items.Add(
                        new CatalogItem(
                            department.Id,
                            department.Code,
                            department.Name,
                            department.IsActive));
                }
            }
            else
            {
                IReadOnlyList<Position> positions =
                    await _hrService.GetPositionsAsync();
                foreach (Position position in positions)
                {
                    _items.Add(
                        new CatalogItem(
                            position.Id,
                            position.Code,
                            position.Name,
                            position.IsActive));
                }
            }
        }
        catch (Exception exception)
        {
            _errorLabel.Text =
                $"Không thể tải {ItemName}: {exception.Message}";
        }
        finally
        {
            SetBusy(false);
        }
    }

    private async Task AddAsync()
    {
        string? code = await DisplayPromptAsync(
            $"Thêm {ItemName}",
            $"Nhập mã {ItemName}:",
            "Tiếp tục",
            "Hủy",
            maxLength: 50);
        if (code is null)
        {
            return;
        }
        string? name = await DisplayPromptAsync(
            $"Thêm {ItemName}",
            $"Nhập tên {ItemName}:",
            "Lưu",
            "Hủy",
            maxLength: 150);
        if (name is null)
        {
            return;
        }

        await RunOperationAsync(
            async () =>
            {
                if (_kind == OrganizationCatalogKind.Departments)
                {
                    DepartmentOperationResult result =
                        await _hrService.CreateDepartmentAsync(
                            new CreateDepartmentRequest(code, name));
                    return (result.IsSuccessful, result.ErrorMessage);
                }

                PositionOperationResult positionResult =
                    await _hrService.CreatePositionAsync(
                        new CreatePositionRequest(code, name));
                return (positionResult.IsSuccessful, positionResult.ErrorMessage);
            });
    }

    private async Task EditAsync(CatalogItem item)
    {
        string? code = await DisplayPromptAsync(
            $"Sửa {ItemName}",
            "Mã",
            "Tiếp tục",
            "Hủy",
            maxLength: 50,
            initialValue: item.Code);
        if (code is null)
        {
            return;
        }
        string? name = await DisplayPromptAsync(
            $"Sửa {ItemName}",
            "Tên",
            "Lưu",
            "Hủy",
            maxLength: 150,
            initialValue: item.Name);
        if (name is null)
        {
            return;
        }

        await RunOperationAsync(
            async () =>
            {
                if (_kind == OrganizationCatalogKind.Departments)
                {
                    DepartmentOperationResult result =
                        await _hrService.UpdateDepartmentAsync(
                            new UpdateDepartmentRequest(item.Id, code, name));
                    return (result.IsSuccessful, result.ErrorMessage);
                }

                PositionOperationResult positionResult =
                    await _hrService.UpdatePositionAsync(
                        new UpdatePositionRequest(item.Id, code, name));
                return (positionResult.IsSuccessful, positionResult.ErrorMessage);
            });
    }

    private async Task ToggleActiveAsync(CatalogItem item)
    {
        string action = item.IsActive ? "ngừng sử dụng" : "kích hoạt lại";
        bool confirmed = await DisplayAlert(
            "Xác nhận",
            $"Bạn có chắc muốn {action} {ItemName} “{item.Name}”?",
            action,
            "Hủy");
        if (!confirmed)
        {
            return;
        }

        await RunOperationAsync(
            async () =>
            {
                if (_kind == OrganizationCatalogKind.Departments)
                {
                    DepartmentOperationResult result = item.IsActive
                        ? await _hrService.DeactivateDepartmentAsync(item.Id)
                        : await _hrService.ReactivateDepartmentAsync(item.Id);
                    return (result.IsSuccessful, result.ErrorMessage);
                }

                PositionOperationResult positionResult = item.IsActive
                    ? await _hrService.DeactivatePositionAsync(item.Id)
                    : await _hrService.ReactivatePositionAsync(item.Id);
                return (
                    positionResult.IsSuccessful,
                    positionResult.ErrorMessage);
            });
    }

    private async Task RunOperationAsync(
        Func<Task<(bool IsSuccessful, string? ErrorMessage)>> operation)
    {
        if (_isBusy)
        {
            return;
        }

        SetBusy(true);
        _errorLabel.Text = null;
        try
        {
            (bool success, string? message) = await operation();
            if (!success)
            {
                _errorLabel.Text =
                    message ?? $"Không thể lưu {ItemName}.";
                return;
            }

            await LoadAfterOperationAsync();
        }
        catch (Exception exception)
        {
            _errorLabel.Text =
                $"Không thể cập nhật {ItemName}: {exception.Message}";
        }
        finally
        {
            SetBusy(false);
        }
    }

    private async Task LoadAfterOperationAsync()
    {
        SetBusy(false);
        await LoadAsync();
    }

    private void SetBusy(bool busy)
    {
        _isBusy = busy;
        _activityIndicator.IsRunning = busy;
        if (Content is Grid grid
            && grid.Children.LastOrDefault() is Grid overlay)
        {
            overlay.IsVisible = busy;
        }
    }

    private sealed record CatalogItem(
        Guid Id,
        string Code,
        string Name,
        bool IsActive)
    {
        public string StatusText =>
            IsActive ? "Đang sử dụng" : "Ngừng sử dụng";
    }

    private sealed class ActiveActionTextConverter : IValueConverter
    {
        public object Convert(
            object? value,
            Type targetType,
            object? parameter,
            System.Globalization.CultureInfo culture) =>
            value is true ? "Ngừng sử dụng" : "Kích hoạt lại";

        public object ConvertBack(
            object? value,
            Type targetType,
            object? parameter,
            System.Globalization.CultureInfo culture) =>
            throw new NotSupportedException();
    }

    private sealed class ActiveActionColorConverter : IValueConverter
    {
        public object Convert(
            object? value,
            Type targetType,
            object? parameter,
            System.Globalization.CultureInfo culture) =>
            value is true
                ? Color.FromArgb("#FEE4E2")
                : Color.FromArgb("#DCFCE7");

        public object ConvertBack(
            object? value,
            Type targetType,
            object? parameter,
            System.Globalization.CultureInfo culture) =>
            throw new NotSupportedException();
    }

    private sealed class ActiveActionTextColorConverter : IValueConverter
    {
        public object Convert(
            object? value,
            Type targetType,
            object? parameter,
            System.Globalization.CultureInfo culture) =>
            value is true
                ? Color.FromArgb("#B42318")
                : Color.FromArgb("#067647");

        public object ConvertBack(
            object? value,
            Type targetType,
            object? parameter,
            System.Globalization.CultureInfo culture) =>
            throw new NotSupportedException();
    }
}
