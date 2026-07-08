using HRMS.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace HRMS.Application.Interfaces
{
    public interface IEmployeeRepository
    {
        //GetEmployee details by employeeId
        Task<EmployeeDto> GetEmployeeByIdAsync(int employeeId);
        //Add employees
        Task<EmployeeDto> CreateEmployeeAsync(EmployeeDto dto);
        //Update employee details
        Task<bool> UpdateEmployeeAsync(EmployeeDto dto);
        //Delete employee
        Task<bool> DeleteEmployeeAsync(int employeeId);

        Task<List<EmployeeDto>> GetAllEmployeesAsync();
    }
}
