using System;
using System.Collections.Generic;
using System.Text;

using HRMS.Application.DTOs;
using HRMS.Application.Interfaces;

namespace HRMS.Application.Features.Dashboard.Handlers
{
    public class GetDepartmentDistributionHandler
    {
        private readonly IDepartmentRepository
            _departmentRepository;

        public GetDepartmentDistributionHandler(
            IDepartmentRepository departmentRepository)
        {
            _departmentRepository =
                departmentRepository;
        }

        public async Task<List<DepartmentChartDto>>
            Handle()
        {
            return await _departmentRepository
                .GetDepartmentDistributionAsync();
        }
    }
}