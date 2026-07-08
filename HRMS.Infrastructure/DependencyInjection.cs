using HRMS.Application.Features.Dashboard.Handlers;
using HRMS.Application.Features.Employees.Handlers;
using HRMS.Application.Interfaces;
using HRMS.Domain.Interfaces;
using HRMS.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace HRMS.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection
            AddInfrastructure(
                this IServiceCollection services)
        {

            // ✅ Repositories

            services.AddScoped<
                IEmployeeRepository,
                EmployeeRepository>();

            services.AddScoped<
                IAttendanceRepository,
                AttendanceRepository>();
    services.AddScoped<
    IDepartmentRepository,
    DepartmentRepository>();


            // ✅ Employee Handlers

            services.AddScoped<
                GetEmployeeByIdHandler>();

            services.AddScoped<
                CreateEmployeeHandler>();

            services.AddScoped<
                UpdateEmployeeHandler>();

            services.AddScoped<
                DeleteEmployeeHandler>();

            services.AddScoped<
                GetAllEmployeesHandler>();
            services.AddScoped<
    GetDepartmentDistributionHandler>();


            // ✅ Dashboard Handler

            services.AddScoped<
                GetDashboardHandler>();





            return services;
        }
    }
}