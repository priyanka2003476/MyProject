using HRMS.Application.DTOs;
using HRMS.Application.Interfaces;
using HRMS.Domain.Interfaces;
using HRMS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HRMS.Infrastructure.Repositories
{
    public class AttendanceRepository : IAttendanceRepository
    {
        private readonly HrmsDbContext _context;

        public AttendanceRepository(
            HrmsDbContext context)
        {
            _context = context;
        }

        // =====================================================
        // Dashboard Analytics
        // Returns employee attendance statistics
        // based on selected month and year
        // =====================================================

        public async Task<DashboardDto> GetDashboardDataAsync(
       int month,
       int year)
        {
            // Filter attendance records
            // for selected month and year

            var attendance =
                _context.Attendances
                    .Where(a =>
                        a.Date.HasValue &&
                        a.Date.Value.Month == month &&
                        a.Date.Value.Year == year);

            var dashboard = new DashboardDto
            {
                // Total employees in organization

                TotalEmployees =
                    await _context.Employees.CountAsync(),

                // Total Present Employees

                PresentEmployees =
                    await attendance
                        .CountAsync(a =>
                            a.Status == "Present"),

                // Total Absent Employees

                AbsentEmployees =
                    await attendance
                        .CountAsync(a =>
                            a.Status == "Absent"),

                // Total Employees On Leave

                LeaveEmployees =
                    await attendance
                        .CountAsync(a =>
                            a.Status == "Leave"),

                // Total Work From Home Employees

                WFHEmployees =
                    await attendance
                        .CountAsync(a =>
                            a.Status == "WFH"),

                // Selected Filter Information

                SelectedMonth = month,

                SelectedYear = year,

                MonthName =
                    new DateTime(year, month, 1)
                        .ToString("MMMM")
            };

            return dashboard;
        }
    }
}