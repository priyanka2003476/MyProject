using HRMS.Application.DTOs;
using HRMS.Application.Features.Employees.Queries;
using HRMS.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace HRMS.Application.Features.Employees.Handlers
{
    public class GetAllEmployeesHandler
    {
        private readonly IEmployeeRepository _repo;

        public GetAllEmployeesHandler(IEmployeeRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<EmployeeDto>> Handle(GetAllEmployeesQuery query)
        {
            // 🔥 Optional safety
            if (query == null)
                throw new Exception("Invalid request");

            var employees = await _repo.GetAllEmployeesAsync();

            return employees ?? new List<EmployeeDto>();
        }
    }
}