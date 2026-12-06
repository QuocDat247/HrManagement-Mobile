using HrManagement.Application.Authentication;
using HrManagement.Application.Auditing;
using HrManagement.Application.Authorization;
using HrManagement.Application.Employees.EmploymentHistories;
using HrManagement.Application.Employees.OrganizationAssignments;
using HrManagement.Application.Employees.Profiles;
using HrManagement.Application.Employees.Profiles.Completion;
using HrManagement.Application.Organization.Assignments;
using HrManagement.Application.Organization.Departments;
using HrManagement.Application.Organization.Positions;
using HrManagement.Infrastructure.Authentication;
using HrManagement.Infrastructure.DependencyInjection;
using HrManagement.Infrastructure.Employees;
using HrManagement.Infrastructure.Employees.Profiles;
using HrManagement.Infrastructure.Organization.Assignments;
using HrManagement.Infrastructure.Organization.Departments;
using HrManagement.Infrastructure.Organization.Positions;
using HrManagement.Mobile.Services;
using HrManagement.Mobile.ViewModels;
using HrManagement.Mobile.Views;
using Microsoft.Extensions.DependencyInjection;

namespace HrManagement.Mobile;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        SQLitePCL.Batteries_V2.Init();

        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.Services.AddSingleton(TimeProvider.System);
        builder.Services.AddSingleton<CurrentUserSession>();
        builder.Services.AddSingleton<IUserSession>(
            services => services.GetRequiredService<CurrentUserSession>());
        builder.Services.AddSingleton<ICurrentUserContext>(
            services => services.GetRequiredService<CurrentUserSession>());
        builder.Services.AddSingleton<IAuditEntryFactory, AuditEntryFactory>();
        builder.Services.AddTransient<IAuthenticationService, RealAuthenticationService>();
        builder.Services.AddInfrastructure();
        builder.Services.AddSingleton<
            IEmployeeEmergencyContactRepository,
            EfEmployeeEmergencyContactRepository>();
        builder.Services.AddScoped<
            IDepartmentRepository,
            EfDepartmentRepository>();
        builder.Services.AddScoped<
            IPositionRepository,
            EfPositionRepository>();
        builder.Services.AddScoped<DepartmentService>();
        builder.Services.AddScoped<IDepartmentService>(
            services =>
                new AuthorizedDepartmentService(
                    services.GetRequiredService<DepartmentService>(),
                    services.GetRequiredService<IAuthorizationGuard>()));
        builder.Services.AddScoped<PositionService>();
        builder.Services.AddScoped<IPositionService>(
            services =>
                new AuthorizedPositionService(
                    services.GetRequiredService<PositionService>(),
                    services.GetRequiredService<IAuthorizationGuard>()));
        builder.Services.AddSingleton<
            IEmploymentHistoryService,
            EmploymentHistoryService>();
        builder.Services.AddSingleton<
            IEmployeeOrganizationHistoryService,
            EmployeeOrganizationHistoryService>();
        builder.Services.AddSingleton<
            IEmployeeOrganizationTransferPersistence,
            EfEmployeeOrganizationTransferPersistence>();
        builder.Services.AddSingleton<
            IEmployeeProfileCompletionPolicy,
            EmployeeProfileCompletionPolicy>();
        builder.Services.AddTransient<
            IEmployeeProfileCompletionService,
            EmployeeProfileCompletionService>();
        builder.Services.AddSingleton<
            IEmployeeOrganizationBackfillService,
            EfEmployeeOrganizationBackfillService>();

        builder.Services.AddSingleton<IMobileHrService, MobileHrService>();
        builder.Services.AddSingleton<IMobileNavigationService, MobileNavigationService>();
        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<DashboardViewModel>();
        builder.Services.AddTransient<EmployeesViewModel>();
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<DashboardPage>();
        builder.Services.AddTransient<EmployeesPage>();
        builder.Services.AddTransient<AppShell>();

        return builder.Build();
    }
}
