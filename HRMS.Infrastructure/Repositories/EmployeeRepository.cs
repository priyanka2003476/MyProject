using HRMS.Application.DTOs;
using HRMS.Application.Interfaces;
using HRMS.Infrastructure.Data;
using HRMS.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace HRMS.Infrastructure.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly HrmsDbContext _context;

        public EmployeeRepository(HrmsDbContext context)
        {
            _context = context;
        }
        public async Task<List<EmployeeDto>> GetAllEmployeesAsync()
        {
            return await _context.Employees
                .AsNoTracking()
                .Select(e => new EmployeeDto
                {
                    EmployeeId = e.EmployeeId,
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                    Email = e.Email,
                    PhoneNumber = e.Phone,
                    JoinDate = e.JoinDate,
                    DepartmentId = e.DepartmentId,
                    Status = e.Status
                })
                .ToListAsync();
        }
        //GetEployeeDetails by EmployeeId
        public async Task<EmployeeDto?> GetEmployeeByIdAsync(int employeeId)
        {
            var employee = await _context.Employees
                .AsNoTracking()
                .Where(e => e.EmployeeId == employeeId)
                .Select(e => new EmployeeDto
                {
                    EmployeeId = e.EmployeeId,
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                    Email = e.Email,
                    PhoneNumber = e.Phone,
                    DateOfBirth = e.DateOfBirth,
                    JoinDate = e.JoinDate,
                    DepartmentId = e.DepartmentId,
                    Status = e.Status
                })
                .FirstOrDefaultAsync();
            return employee;
        }

        //CREATE employee
        public async Task<EmployeeDto> CreateEmployeeAsync(EmployeeDto dto)
        {

            var employee = new Employee
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Phone = dto.PhoneNumber,
                DateOfBirth = dto.DateOfBirth,
                JoinDate = dto.JoinDate,
                DepartmentId = dto.DepartmentId,
                Status = dto.Status
            };
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();
            return dto; //return new Id
        }

        //UPDATE employee
        public async Task<bool> UpdateEmployeeAsync(EmployeeDto dto)
        {
            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.EmployeeId == dto.EmployeeId);

            if (employee == null)
                return false;

            // 🔥 Strings (avoid null + empty overwrite)
            if (!string.IsNullOrWhiteSpace(dto.FirstName))
                employee.FirstName = dto.FirstName;

            if (!string.IsNullOrWhiteSpace(dto.LastName))
                employee.LastName = dto.LastName;

            if (!string.IsNullOrWhiteSpace(dto.Email))
                employee.Email = dto.Email;

            if (!string.IsNullOrWhiteSpace(dto.PhoneNumber))
                employee.Phone = dto.PhoneNumber;

            if (!string.IsNullOrWhiteSpace(dto.Status))
                employee.Status = dto.Status;

            // 🔥 Nullable value types
            if (dto.DateOfBirth.HasValue)
                employee.DateOfBirth = dto.DateOfBirth.Value;

            if (dto.JoinDate.HasValue)
                employee.JoinDate = dto.JoinDate.Value;

            if (dto.DepartmentId.HasValue)
                employee.DepartmentId = dto.DepartmentId.Value;

            await _context.SaveChangesAsync();
            return true;
        }
        //Delete employee
        public async Task<bool> DeleteEmployeeAsync(int employeeId)
        {
            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.EmployeeId == employeeId);
            if (employee == null)
                return false;
            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}






