using HrManagement.Mobile.Views;
using HrManagement.Mobile.Services;

namespace HrManagement.Mobile;

public partial class AppShell : Shell
{
    public AppShell(
        DashboardPage dashboardPage,
        EmployeesPage employeesPage,
        IMobileHrService hrService)
    {
        InitializeComponent();

        var tabBar = new TabBar();
        var dashboardTab = new Tab { Title = "Tổng quan" };
        dashboardTab.Items.Add(
            new ShellContent
            {
                Title = "Tổng quan",
                Content = dashboardPage
            });

        var employeesTab = new Tab { Title = "Nhân viên" };
        employeesTab.Items.Add(
            new ShellContent
            {
                Title = "Nhân viên",
                Content = employeesPage
            });

        var departmentsTab = new Tab { Title = "Phòng ban" };
        departmentsTab.Items.Add(
            new ShellContent
            {
                Title = "Phòng ban",
                Content = new OrganizationCatalogPage(
                    hrService,
                    OrganizationCatalogKind.Departments)
            });

        var positionsTab = new Tab { Title = "Chức danh" };
        positionsTab.Items.Add(
            new ShellContent
            {
                Title = "Chức danh",
                Content = new OrganizationCatalogPage(
                    hrService,
                    OrganizationCatalogKind.Positions)
            });

        tabBar.Items.Add(dashboardTab);
        tabBar.Items.Add(employeesTab);
        tabBar.Items.Add(departmentsTab);
        tabBar.Items.Add(positionsTab);
        Items.Add(tabBar);
    }
}
