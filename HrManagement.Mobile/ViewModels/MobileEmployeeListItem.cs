using HrManagement.Domain.Employees;
using HrManagement.Application.Employees.Profiles.Completion;

namespace HrManagement.Mobile.ViewModels;

public sealed class MobileEmployeeListItem
{
    public Employee Employee { get; }
    public bool RequiresProfileCompletion { get; }
    public string ProfileCompletionLabel { get; }
    public string StatusLabel => Employee.Status switch
    {
        EmployeeStatus.Active => "Đang làm việc",
        EmployeeStatus.OnLeave => "Đang nghỉ",
        EmployeeStatus.Inactive => "Ngừng hoạt động",
        _ => "Không xác định"
    };

    public MobileEmployeeListItem(
        Employee employee,
        EmployeeProfileCompletionResult completion)
    {
        Employee = employee;
        RequiresProfileCompletion = completion.RequiresCompletion;
        ProfileCompletionLabel = completion.RequiresCompletion
            ? $"Hồ sơ cần bổ sung ({completion.MissingRequirements.Count})"
            : "Hồ sơ đầy đủ";
    }
}
