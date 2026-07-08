using HRMS.Application.DTOs;
using HRMS.Application.Features.Employees.Queries;
using HRMS.Application.Interfaces;

namespace HRMS.Application.Features.Employees.Handlers
{
    public class GetEmployeeByIdHandler
    {
        private readonly IEmployeeRepository _repository;

        public GetEmployeeByIdHandler(IEmployeeRepository repository)
        {
            _repository = repository;
        }

        public async Task<EmployeeDto> Handle(GetEmployeeByIdQuery query)
        {
            // 🔥 STEP 1: NULL CHECK
            if (query == null)
                throw new Exception("Invalid request");

            // 🔥 STEP 2: VALIDATE ID
            if (query.EmployeeId <= 0)
                throw new Exception("Invalid Employee Id");

            // 🔥 STEP 3: FETCH DATA
            var employee = await _repository.GetEmployeeByIdAsync(query.EmployeeId);

            // 🔥 STEP 4: HANDLE NOT FOUND
            if (employee == null)
                throw new Exception("Employee not found");

            return employee;
        }
    }
}