using HRMS.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace HRMS.Application.Features.Employees.Commands
{
    public class UpdateEmployeeCommand
    {
        public EmployeeDto Employee { get; }
        public UpdateEmployeeCommand(EmployeeDto employee)
        {
            // ✅ Safety check (recommended)
            Employee = employee ?? throw new ArgumentNullException(nameof(employee));
        }
    }
}
