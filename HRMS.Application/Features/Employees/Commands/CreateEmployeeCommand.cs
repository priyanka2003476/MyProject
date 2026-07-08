using HRMS.Application.DTOs;

namespace HRMS.Application.Features.Employees.Commands
{
    public class CreateEmployeeCommand
    {
        public EmployeeDto Employee { get; }

        public CreateEmployeeCommand(EmployeeDto employee)
        {
            // ✅ Basic null check (optional safety, not full validation)
            Employee = employee ?? throw new ArgumentNullException(nameof(employee));
        }
    }
}