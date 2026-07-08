using HRMS.Application.Features.Employees.Commands;
using HRMS.Application.Interfaces;

namespace HRMS.Application.Features.Employees.Handlers
{
    public class DeleteEmployeeHandler
    {
        private readonly IEmployeeRepository _repo;

        public DeleteEmployeeHandler(IEmployeeRepository repo)
        {
            _repo = repo;
        }

        public async Task<bool> Handle(DeleteEmployeeCommand command)
        {
            // 🔥 STEP 1: NULL CHECK
            if (command == null)
                throw new Exception("Invalid request");

            // 🔥 STEP 2: VALIDATE ID
            if (command.EmployeeId <= 0)
                throw new Exception("Invalid Employee Id");

            // 🔥 STEP 3: CHECK IF EMPLOYEE EXISTS
            var existingEmployee = await _repo.GetEmployeeByIdAsync(command.EmployeeId);

            if (existingEmployee == null)
                throw new Exception("Employee not found");

            // 🔥 STEP 4: DELETE
            return await _repo.DeleteEmployeeAsync(command.EmployeeId);
        }
    }
}