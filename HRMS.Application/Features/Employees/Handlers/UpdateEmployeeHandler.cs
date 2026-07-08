using HRMS.Application.Features.Employees.Commands;
using HRMS.Application.Interfaces;
using HRMS.Application.DTOs;

namespace HRMS.Application.Features.Employees.Handlers
{
    public class UpdateEmployeeHandler
    {
        private readonly IEmployeeRepository _repo;

        public UpdateEmployeeHandler(IEmployeeRepository repo)
        {
            _repo = repo;
        }

        public async Task<bool> Handle(UpdateEmployeeCommand command)
        {
            // 🔥 STEP 1: NULL CHECK
            if (command == null || command.Employee == null)
                throw new Exception("Employee data is required");

            // 🔥 STEP 2: VALIDATION
            ValidateEmployee(command.Employee);

            // 🔥 STEP 3: CHECK IF EMPLOYEE EXISTS
            var existingEmployee = await _repo.GetEmployeeByIdAsync(command.Employee.EmployeeId);

            if (existingEmployee == null)
                throw new Exception("Employee not found");

            // 🔥 STEP 4: UPDATE
            return await _repo.UpdateEmployeeAsync(command.Employee);
        }

        // 🔥 VALIDATION METHOD
        private void ValidateEmployee(EmployeeDto dto)
        {
            if (dto.EmployeeId <= 0)
                throw new Exception("Invalid Employee Id");

            // 🔹 Only validate if provided

            if (dto.FirstName != null && string.IsNullOrWhiteSpace(dto.FirstName))
                throw new Exception("First Name cannot be empty");

            if (dto.LastName != null && string.IsNullOrWhiteSpace(dto.LastName))
                throw new Exception("Last Name cannot be empty");

            if (dto.Email != null)
            {
                if (string.IsNullOrWhiteSpace(dto.Email))
                    throw new Exception("Email cannot be empty");

                if (!dto.Email.Contains("@"))
                    throw new Exception("Invalid Email format");
            }

            if (dto.PhoneNumber != null && string.IsNullOrWhiteSpace(dto.PhoneNumber))
                throw new Exception("Phone number cannot be empty");

            if (dto.DepartmentId < 0)
                throw new Exception("Invalid Department");


        }
    }
    }
