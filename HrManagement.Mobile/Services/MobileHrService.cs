using HrManagement.Application.Authentication;
using HrManagement.Application.Authentication.Bootstrap;
using HrManagement.Application.Authentication.Recovery;
using HrManagement.Application.Dashboard;
using HrManagement.Application.Employees;
using HrManagement.Application.Employees.EmploymentHistories;
using HrManagement.Application.Employees.OrganizationAssignments;
using HrManagement.Application.Employees.Profiles;
using HrManagement.Application.Employees.Profiles.Completion;
using HrManagement.Application.Organization.Departments;
using HrManagement.Application.Organization.Positions;
using HrManagement.Domain.Employees;
using HrManagement.Domain.Employees.Profiles;
using HrManagement.Domain.Organization.Departments;
using HrManagement.Domain.Organization.Positions;
using HrManagement.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace HrManagement.Mobile.Services;

public sealed class MobileHrService : IMobileHrService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IUserSession _userSession;
    private readonly SemaphoreSlim _initializationLock = new(1, 1);
    private bool _isDatabaseInitialized;

    public MobileHrService(
        IServiceScopeFactory scopeFactory,
        IUserSession userSession)
    {
        _scopeFactory = scopeFactory;
        _userSession = userSession;
    }

    public async Task InitializeDatabaseAsync(
        CancellationToken cancellationToken = default)
    {
        await _initializationLock.WaitAsync(cancellationToken);

        try
        {
            if (_isDatabaseInitialized)
            {
                return;
            }

            using IServiceScope scope = _scopeFactory.CreateScope();
            DatabaseInitializer initializer =
                scope.ServiceProvider.GetRequiredService<DatabaseInitializer>();

            await initializer.InitializeAsync(cancellationToken);
            _isDatabaseInitialized = true;
        }
        finally
        {
            _initializationLock.Release();
        }
    }

    public Task<bool> IsInitialOwnerSetupRequiredAsync(
        CancellationToken cancellationToken = default)
    {
        return InScopeAsync(
            provider =>
                provider.GetRequiredService<IInitialOwnerBootstrapService>()
                    .IsBootstrapRequiredAsync(cancellationToken));
    }

    public Task<OwnerBootstrapResult> CreateInitialOwnerAsync(
        string username,
        string displayName,
        string password,
        CancellationToken cancellationToken = default)
    {
        return InScopeAsync(
            provider =>
                provider.GetRequiredService<IInitialOwnerBootstrapService>()
                    .CreateInitialOwnerAsync(
                        username,
                        displayName,
                        password,
                        cancellationToken));
    }

    public Task<AuthenticationResult> LoginAsync(
        string username,
        string password,
        CancellationToken cancellationToken = default)
    {
        return InScopeAsync(
            provider =>
                provider.GetRequiredService<IAuthenticationService>()
                    .LoginAsync(username, password, cancellationToken));
    }

    public Task<OwnerPasswordRecoveryResult> RecoverOwnerPasswordAsync(
        OwnerPasswordRecoveryRequest request,
        CancellationToken cancellationToken = default) =>
        InScopeAsync(
            provider =>
                provider.GetRequiredService<IOwnerPasswordRecoveryService>()
                    .RecoverAsync(request, cancellationToken));

    public Task<DashboardSummary> GetDashboardSummaryAsync(
        CancellationToken cancellationToken = default)
    {
        return InScopeAsync(
            provider =>
                provider.GetRequiredService<IDashboardService>()
                    .GetSummaryAsync(cancellationToken));
    }

    public Task<IReadOnlyList<Employee>> GetEmployeesAsync(
        EmployeeFilter? filter = null,
        CancellationToken cancellationToken = default)
    {
        return InScopeAsync(
            provider =>
                provider.GetRequiredService<IEmployeeService>()
                    .GetEmployeesAsync(filter, cancellationToken));
    }

    public Task<IReadOnlyList<Department>> GetDepartmentsAsync(
        CancellationToken cancellationToken = default) =>
        InScopeAsync(
            provider =>
                provider.GetRequiredService<IDepartmentService>()
                    .GetDepartmentsAsync(cancellationToken));

    public Task<IReadOnlyList<Position>> GetPositionsAsync(
        CancellationToken cancellationToken = default) =>
        InScopeAsync(
            provider =>
                provider.GetRequiredService<IPositionService>()
                    .GetPositionsAsync(cancellationToken));

    public Task<DepartmentOperationResult> CreateDepartmentAsync(
        CreateDepartmentRequest request,
        CancellationToken cancellationToken = default) =>
        InScopeAsync(
            provider =>
                provider.GetRequiredService<IDepartmentService>()
                    .CreateDepartmentAsync(request, cancellationToken));

    public Task<DepartmentOperationResult> UpdateDepartmentAsync(
        UpdateDepartmentRequest request,
        CancellationToken cancellationToken = default) =>
        InScopeAsync(
            provider =>
                provider.GetRequiredService<IDepartmentService>()
                    .UpdateDepartmentAsync(request, cancellationToken));

    public Task<DepartmentOperationResult> DeactivateDepartmentAsync(
        Guid departmentId,
        CancellationToken cancellationToken = default) =>
        InScopeAsync(
            provider =>
                provider.GetRequiredService<IDepartmentService>()
                    .DeactivateDepartmentAsync(departmentId, cancellationToken));

    public Task<DepartmentOperationResult> ReactivateDepartmentAsync(
        Guid departmentId,
        CancellationToken cancellationToken = default) =>
        InScopeAsync(
            provider =>
                provider.GetRequiredService<IDepartmentService>()
                    .ReactivateDepartmentAsync(departmentId, cancellationToken));

    public Task<PositionOperationResult> CreatePositionAsync(
        CreatePositionRequest request,
        CancellationToken cancellationToken = default) =>
        InScopeAsync(
            provider =>
                provider.GetRequiredService<IPositionService>()
                    .CreatePositionAsync(request, cancellationToken));

    public Task<PositionOperationResult> UpdatePositionAsync(
        UpdatePositionRequest request,
        CancellationToken cancellationToken = default) =>
        InScopeAsync(
            provider =>
                provider.GetRequiredService<IPositionService>()
                    .UpdatePositionAsync(request, cancellationToken));

    public Task<PositionOperationResult> DeactivatePositionAsync(
        Guid positionId,
        CancellationToken cancellationToken = default) =>
        InScopeAsync(
            provider =>
                provider.GetRequiredService<IPositionService>()
                    .DeactivatePositionAsync(positionId, cancellationToken));

    public Task<PositionOperationResult> ReactivatePositionAsync(
        Guid positionId,
        CancellationToken cancellationToken = default) =>
        InScopeAsync(
            provider =>
                provider.GetRequiredService<IPositionService>()
                    .ReactivatePositionAsync(positionId, cancellationToken));

    public Task<CreateEmployeeResult> CreateEmployeeAsync(
        CreateEmployeeRequest request,
        CancellationToken cancellationToken = default) =>
        InScopeAsync(
            provider =>
                provider.GetRequiredService<IEmployeeService>()
                    .CreateEmployeeAsync(request, cancellationToken));

    public Task<UpdateEmployeeResult> UpdateEmployeeAsync(
        UpdateEmployeeRequest request,
        CancellationToken cancellationToken = default) =>
        InScopeAsync(
            provider =>
                provider.GetRequiredService<IEmployeeService>()
                    .UpdateEmployeeAsync(request, cancellationToken));

    public Task<DeactivateEmployeeResult> DeactivateEmployeeAsync(
        Guid employeeId,
        DateOnly terminationDate,
        CancellationToken cancellationToken = default) =>
        InScopeAsync(
            provider =>
                provider.GetRequiredService<IEmployeeService>()
                    .DeactivateEmployeeAsync(
                        employeeId,
                        terminationDate,
                        cancellationToken));

    public Task<CancelEmployeeDeactivationResult> CancelDeactivationAsync(
        Guid employeeId,
        EmployeeStatus restoredStatus,
        CancellationToken cancellationToken = default) =>
        InScopeAsync(
            provider =>
                provider.GetRequiredService<IEmployeeService>()
                    .CancelDeactivationAsync(
                        employeeId,
                        restoredStatus,
                        cancellationToken));

    public Task<RehireEmployeeResult> RehireEmployeeAsync(
        Guid employeeId,
        DateOnly rehireDate,
        EmployeeStatus rehireStatus,
        CancellationToken cancellationToken = default) =>
        InScopeAsync(
            provider =>
                provider.GetRequiredService<IEmployeeService>()
                    .RehireEmployeeAsync(
                        employeeId,
                        rehireDate,
                        rehireStatus,
                        cancellationToken));

    public Task<TransferEmployeeOrganizationResult> TransferEmployeeAsync(
        TransferEmployeeOrganizationRequest request,
        CancellationToken cancellationToken = default) =>
        InScopeAsync(
            provider =>
                provider.GetRequiredService<IEmployeeOrganizationTransferService>()
                    .TransferAsync(request, cancellationToken));

    public Task<EmployeeEmploymentHistoryDetails> GetEmploymentHistoryAsync(
        Guid employeeId,
        CancellationToken cancellationToken = default) =>
        InScopeAsync(
            provider =>
                provider.GetRequiredService<IEmploymentHistoryService>()
                    .GetHistoryAsync(employeeId, cancellationToken));

    public Task<EmployeeOrganizationAssignmentHistoryDetails> GetOrganizationHistoryAsync(
        Guid employeeId,
        CancellationToken cancellationToken = default) =>
        InScopeAsync(
            provider =>
                provider.GetRequiredService<IEmployeeOrganizationHistoryService>()
                    .GetHistoryAsync(employeeId, cancellationToken));

    public Task<EmployeeProfileCompletionResult> EvaluateProfileCompletionAsync(
        Employee employee,
        CancellationToken cancellationToken = default) =>
        InScopeAsync(
            provider =>
                provider.GetRequiredService<IEmployeeProfileCompletionService>()
                    .EvaluateAsync(employee, cancellationToken));

    public Task<EmployeePersonalProfileDetails> GetPersonalProfileAsync(
        Guid employeeId,
        CancellationToken cancellationToken = default) =>
        InScopeAsync(
            provider =>
                provider.GetRequiredService<IEmployeePersonalProfileService>()
                    .GetProfileAsync(employeeId, cancellationToken));

    public Task<SaveEmployeePersonalProfileResult> SavePersonalProfileAsync(
        SaveEmployeePersonalProfileRequest request,
        CancellationToken cancellationToken = default) =>
        InScopeAsync(
            provider =>
                provider.GetRequiredService<IEmployeePersonalProfileService>()
                    .SaveProfileAsync(request, cancellationToken));

    public Task<EmployeeAddressBookDetails> GetAddressesAsync(
        Guid employeeId,
        CancellationToken cancellationToken = default) =>
        InScopeAsync(
            provider =>
                provider.GetRequiredService<IEmployeeAddressService>()
                    .GetAddressesAsync(employeeId, cancellationToken));

    public Task<EmployeeAddressOperationResult> SaveAddressAsync(
        SaveEmployeeAddressRequest request,
        CancellationToken cancellationToken = default) =>
        InScopeAsync(
            provider =>
                provider.GetRequiredService<IEmployeeAddressService>()
                    .SaveAddressAsync(request, cancellationToken));

    public Task<EmployeeAddressOperationResult> DeleteAddressAsync(
        Guid employeeId,
        EmployeeAddressType type,
        CancellationToken cancellationToken = default) =>
        InScopeAsync(
            provider =>
                provider.GetRequiredService<IEmployeeAddressService>()
                    .DeleteAddressAsync(employeeId, type, cancellationToken));

    public Task<IReadOnlyList<EmployeeEmergencyContactDetails>>
        GetEmergencyContactsAsync(
            Guid employeeId,
            CancellationToken cancellationToken = default) =>
        InScopeAsync(
            provider =>
                provider.GetRequiredService<IEmployeeEmergencyContactService>()
                    .GetContactsAsync(employeeId, cancellationToken));

    public Task<EmployeeEmergencyContactOperationResult>
        SaveEmergencyContactAsync(
            SaveEmployeeEmergencyContactRequest request,
            CancellationToken cancellationToken = default) =>
        InScopeAsync(
            provider =>
                provider.GetRequiredService<IEmployeeEmergencyContactService>()
                    .SaveContactAsync(request, cancellationToken));

    public Task<EmployeeEmergencyContactOperationResult>
        DeleteEmergencyContactAsync(
            Guid employeeId,
            Guid contactId,
            CancellationToken cancellationToken = default) =>
        InScopeAsync(
            provider =>
                provider.GetRequiredService<IEmployeeEmergencyContactService>()
                    .DeleteContactAsync(employeeId, contactId, cancellationToken));

    public Task<IReadOnlyList<EmployeeIdentificationRecordDetails>>
        GetIdentificationRecordsAsync(
            Guid employeeId,
            CancellationToken cancellationToken = default) =>
        InScopeAsync(
            provider =>
                provider.GetRequiredService<IEmployeeIdentificationRecordService>()
                    .GetRecordsAsync(employeeId, cancellationToken));

    public Task<EmployeeIdentificationRecordOperationResult>
        SaveIdentificationRecordAsync(
            SaveEmployeeIdentificationRecordRequest request,
            CancellationToken cancellationToken = default) =>
        InScopeAsync(
            provider =>
                provider.GetRequiredService<IEmployeeIdentificationRecordService>()
                    .SaveRecordAsync(request, cancellationToken));

    public Task<EmployeeIdentificationRecordOperationResult>
        DeleteIdentificationRecordAsync(
            Guid employeeId,
            Guid recordId,
            CancellationToken cancellationToken = default) =>
        InScopeAsync(
            provider =>
                provider.GetRequiredService<IEmployeeIdentificationRecordService>()
                    .DeleteRecordAsync(employeeId, recordId, cancellationToken));

    public void SignOut()
    {
        _userSession.SignOut();
    }

    private async Task<TResult> InScopeAsync<TResult>(
        Func<IServiceProvider, Task<TResult>> operation)
    {
        using IServiceScope scope = _scopeFactory.CreateScope();
        return await operation(scope.ServiceProvider);
    }
}
