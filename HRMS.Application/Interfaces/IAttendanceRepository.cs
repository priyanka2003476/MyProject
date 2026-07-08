using System;
using System.Collections.Generic;
using System.Text;

using HRMS.Application.DTOs;

namespace HRMS.Domain.Interfaces
{
    public interface IAttendanceRepository
    {
        Task<DashboardDto> GetDashboardDataAsync(
            int month,
            int year);
    }
}