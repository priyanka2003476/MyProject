using System;
using System.Collections.Generic;
using System.Text;

using HRMS.Application.DTOs;
using HRMS.Application.Interfaces;
using HRMS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HRMS.Infrastructure.Repositories
{
    public class DepartmentRepository
        : IDepartmentRepository
    {
        private readonly HrmsDbContext _context;

        public DepartmentRepository(
            HrmsDbContext context)
        {
            _context = context;
        }

        // ==================================
        // Department Distribution Analytics
        // ==================================

        public async Task<List<DepartmentChartDto>>
            GetDepartmentDistributionAsync()
        {
            return await _context.Departments
       .Select(d => new DepartmentChartDto
       {
           DepartmentName = d.DepartmentName,
           EmployeeCount = d.Employees.Count()
       })
       .OrderByDescending(d => d.EmployeeCount)
       .Take(10)
       .ToListAsync();
        }
    }
}