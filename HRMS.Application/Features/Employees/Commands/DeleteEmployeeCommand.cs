using HRMS.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace HRMS.Application.Features.Employees.Commands
{
    public class DeleteEmployeeCommand
    {
        public int EmployeeId { get; }
        public DeleteEmployeeCommand(int employeeId)

        {
            // ✅ Basic safety check
            if (employeeId <= 0)
                throw new ArgumentException("Invalid Employee Id");
            EmployeeId = employeeId;
        }
    }
}
