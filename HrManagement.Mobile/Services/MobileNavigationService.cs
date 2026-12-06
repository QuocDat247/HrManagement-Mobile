using Microsoft.Extensions.DependencyInjection;
using HrManagement.Mobile.Views;

namespace HrManagement.Mobile.Services;

public sealed class MobileNavigationService : IMobileNavigationService
{
    private readonly IServiceProvider _services;

    public MobileNavigationService(IServiceProvider services)
    {
        _services = services;
    }

    public void ShowMain()
    {
        SetRootPage(_services.GetRequiredService<AppShell>());
    }

    public void ShowLogin()
    {
        SetRootPage(_services.GetRequiredService<LoginPage>());
    }

    private static void SetRootPage(Page page)
    {
        Window? window =
            Microsoft.Maui.Controls.Application.Current?
                .Windows.FirstOrDefault();

        if (window is null)
        {
            throw new InvalidOperationException(
                "Không tìm thấy cửa sổ ứng dụng để điều hướng.");
        }

        window.Page = page;
    }
}
