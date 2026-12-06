using HrManagement.Application.Authentication;
using HrManagement.Application.Authentication.Bootstrap;
using HrManagement.Application.Authentication.Recovery;
using HrManagement.Application.Dashboard;
using HrManagement.Application.Employees;
using HrManagement.Application.Employees.EmploymentHistories;
using HrManagement.Application.Employees.OrganizationAssignments;
using HrManagement.Application.Employees.Profiles.Completion;
using HrManagement.Application.Employees.Profiles;
using HrManagement.Application.Organization.Departments;
using HrManagement.Application.Organization.Positions;
using HrManagement.Domain.Employees;
using HrManagement.Domain.Employees.Profiles;
using HrManagement.Domain.Organization.Departments;
using HrManagement.Domain.Organization.Positions;

namespace HrManagement.Mobile.Services;

public interface IMobileHrService
{
    Task InitializeDatabaseAsync(
        CancellationToken cancellationToken = default);

    Task<bool> IsInitialOwnerSetupRequiredAsync(
        CancellationToken cancellationToken = default);

    Task<OwnerBootstrapResult> CreateInitialOwnerAsync(
        string username,
        string displayName,
        string password,
        CancellationToken cancellationToken = default);

    Task<AuthenticationResult> LoginAsync(
        string username,
        string password,
        CancellationToken cancellationToken = default);

    Task<OwnerPasswordRecoveryResult> RecoverOwnerPasswordAsync(
        OwnerPasswordRecoveryRequest request,
        CancellationToken cancellationToken = default);

    Task<DashboardSummary> GetDashboardSummaryAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Employee>> GetEmployeesAsync(
        EmployeeFilter? filter = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Department>> GetDepartmentsAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Position>> GetPositionsAsync(
        CancellationToken cancellationToken = default);

    Task<DepartmentOperationResult> CreateDepartmentAsync(
        CreateDepartmentRequest request,
        CancellationToken cancellationToken = default);

    Task<DepartmentOperationResult> UpdateDepartmentAsync(
        UpdateDepartmentRequest request,
        CancellationToken cancellationToken = default);

    Task<DepartmentOperationResult> DeactivateDepartmentAsync(
        Guid departmentId,
        CancellationToken cancellationToken = default);

    Task<DepartmentOperationResult> ReactivateDepartmentAsync(
        Guid departmentId,
        CancellationToken cancellationToken = default);

    Task<PositionOperationResult> CreatePositionAsync(
        CreatePositionRequest request,
        CancellationToken cancellationToken = default);

    Task<PositionOperationResult> UpdatePositionAsync(
        UpdatePositionRequest request,
        CancellationToken cancellationToken = default);

    Task<PositionOperationResult> DeactivatePositionAsync(
        Guid positionId,
        CancellationToken cancellationToken = default);

    Task<PositionOperationResult> ReactivatePositionAsync(
        Guid positionId,
        CancellationToken cancellationToken = default);

    Task<CreateEmployeeResult> CreateEmployeeAsync(
        CreateEmployeeRequest request,
        CancellationToken cancellationToken = default);

    Task<UpdateEmployeeResult> UpdateEmployeeAsync(
        UpdateEmployeeRequest request,
        CancellationToken cancellationToken = default);

    Task<DeactivateEmployeeResult> DeactivateEmployeeAsync(
        Guid employeeId,
        DateOnly terminationDate,
        CancellationToken cancellationToken = default);

    Task<CancelEmployeeDeactivationResult> CancelDeactivationAsync(
        Guid employeeId,
        EmployeeStatus restoredStatus,
        CancellationToken cancellationToken = default);

    Task<RehireEmployeeResult> RehireEmployeeAsync(
        Guid employeeId,
        DateOnly rehireDate,
        EmployeeStatus rehireStatus,
        CancellationToken cancellationToken = default);

    Task<TransferEmployeeOrganizationResult> TransferEmployeeAsync(
        TransferEmployeeOrganizationRequest request,
        CancellationToken cancellationToken = default);

    Task<EmployeeEmploymentHistoryDetails> GetEmploymentHistoryAsync(
        Guid employeeId,
        CancellationToken cancellationToken = default);

    Task<EmployeeOrganizationAssignmentHistoryDetails> GetOrganizationHistoryAsync(
        Guid employeeId,
        CancellationToken cancellationToken = default);

    Task<EmployeeProfileCompletionResult> EvaluateProfileCompletionAsync(
        Employee employee,
        CancellationToken cancellationToken = default);

    Task<EmployeePersonalProfileDetails> GetPersonalProfileAsync(
        Guid employeeId,
        CancellationToken cancellationToken = default);

    Task<SaveEmployeePersonalProfileResult> SavePersonalProfileAsync(
        SaveEmployeePersonalProfileRequest request,
        CancellationToken cancellationToken = default);

    Task<EmployeeAddressBookDetails> GetAddressesAsync(
        Guid employeeId,
        CancellationToken cancellationToken = default);

    Task<EmployeeAddressOperationResult> SaveAddressAsync(
        SaveEmployeeAddressRequest request,
        CancellationToken cancellationToken = default);

    Task<EmployeeAddressOperationResult> DeleteAddressAsync(
        Guid employeeId,
        EmployeeAddressType type,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<EmployeeEmergencyContactDetails>> GetEmergencyContactsAsync(
        Guid employeeId,
        CancellationToken cancellationToken = default);

    Task<EmployeeEmergencyContactOperationResult> SaveEmergencyContactAsync(
        SaveEmployeeEmergencyContactRequest request,
        CancellationToken cancellationToken = default);

    Task<EmployeeEmergencyContactOperationResult> DeleteEmergencyContactAsync(
        Guid employeeId,
        Guid contactId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<EmployeeIdentificationRecordDetails>> GetIdentificationRecordsAsync(
        Guid employeeId,
        CancellationToken cancellationToken = default);

    Task<EmployeeIdentificationRecordOperationResult> SaveIdentificationRecordAsync(
        SaveEmployeeIdentificationRecordRequest request,
        CancellationToken cancellationToken = default);

    Task<EmployeeIdentificationRecordOperationResult> DeleteIdentificationRecordAsync(
        Guid employeeId,
        Guid recordId,
        CancellationToken cancellationToken = default);

    void SignOut();
}
