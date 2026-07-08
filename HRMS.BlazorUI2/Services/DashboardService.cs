using System.Net.Http.Json;
using HRMS.BlazorUI2.Models;

namespace HRMS.BlazorUI2.Services
{
    public class DashboardService
    {
        private readonly HttpClient _http;

        public DashboardService(HttpClient http)
        {
            _http = http;
        }



        public async Task<List<DepartmentChartDto>?>

    //get departmenr distribution 
    GetDepartmentDistribution()
        {
            var response =
                await _http.GetAsync(
                    "api/dashboard/departments");

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content
                .ReadFromJsonAsync<
                    List<DepartmentChartDto>>();
        }

        // ===============================
        // 🔹 GET DASHBOARD DATA
        // ===============================

        public async Task<DashboardDto?>
            GetDashboardData(
                int month,
                int year)
        {
            var response =
                await _http.GetAsync(
                    $"api/dashboard?month={month}&year={year}");

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content
                .ReadFromJsonAsync<DashboardDto>();
        }
    }
}