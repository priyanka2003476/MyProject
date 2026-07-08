using HRMS.Application.DTOs;
using HRMS.Application.Features.Employees.Commands;
using HRMS.Application.Interfaces;

namespace HRMS.Application.Features.Employees.Handlers
{
    public class CreateEmployeeHandler   // 🔥 fixed spelling
    {
        private readonly IEmployeeRepository _repo;

        public CreateEmployeeHandler(IEmployeeRepository repo)
        {
            _repo = repo;
        }

        public async Task<EmployeeDto> Handle(CreateEmployeeCommand command)
        {
            // 🔥 STEP 1: NULL CHECK
            if (command == null || command.Employee == null)
                throw new Exception("Employee data is required");

            // 🔥 STEP 2: VALIDATION
            ValidateEmployee(command.Employee);

            // 🔥 STEP 3: SAVE
            return await _repo.CreateEmployeeAsync(command.Employee);
        }

        // 🔥 VALIDATION METHOD (Clean & reusable)
        private void ValidateEmployee(EmployeeDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.FirstName))
                throw new Exception("First Name is required");

            if (string.IsNullOrWhiteSpace(dto.LastName))
                throw new Exception("Last Name is required");

            if (string.IsNullOrWhiteSpace(dto.Email))
                throw new Exception("Email is required");

            if (!dto.Email.Contains("@"))
                throw new Exception("Invalid Email format");

            if (string.IsNullOrWhiteSpace(dto.PhoneNumber))
                throw new Exception("Phone number is required");

            if (dto.DepartmentId <= 0)
                throw new Exception("Department is required");


        }
    }
}