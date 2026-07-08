using HRMS.Application.DTOs;
using HRMS.Application.Features.Dashboard.Queries;
using HRMS.Domain.Interfaces;

namespace HRMS.Application.Features.Dashboard.Handlers
{
    public class GetDashboardHandler
    {
        private readonly IAttendanceRepository
            _attendanceRepository;

        public GetDashboardHandler(
            IAttendanceRepository attendanceRepository)
        {
            _attendanceRepository =
                attendanceRepository;
        }

        public async Task<DashboardDto> Handle(
            GetDashboardQuery query)
        {
            // Get dashboard data based on
            // selected month and year

            return await _attendanceRepository
                .GetDashboardDataAsync(
                    query.Month,
                    query.Year);
        }
    }
}