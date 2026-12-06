using HrManagement.Domain.Employees;

namespace HrManagement.Mobile.ViewModels;

public sealed record EmployeeStatusFilterOption(
    string DisplayName,
    EmployeeStatus? Status);
