using System;
using System.Collections.Generic;
using System.Text;

namespace HRMS.Application.DTOs
{
    public class DepartmentChartDto
    {
        public string DepartmentName { get; set; }
            = string.Empty;

        public int EmployeeCount { get; set; }
    }
}