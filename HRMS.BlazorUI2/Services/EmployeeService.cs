using System.Net.Http.Json;
using HRMS.BlazorUI2.Models;

namespace HRMS.BlazorUI2.Services
{
    public class EmployeeService
    {
        private readonly HttpClient _http;

        public EmployeeService(HttpClient http)
        {
            _http = http;
        }

        // ===============================
        // 🔹 GET ALL EMPLOYEES
        // ===============================
        public async Task<List<EmployeeDto>> GetEmployees()
        {
            var response = await _http.GetAsync("api/employees");

            if (!response.IsSuccessStatusCode)
                return new List<EmployeeDto>();

            var data = await response.Content.ReadFromJsonAsync<List<EmployeeDto>>();
            return data ?? new List<EmployeeDto>();
        }

        // ===============================
        // 🔹 GET BY ID
        // ===============================
        public async Task<EmployeeDto?> GetEmployeeById(int id)
        {
            var response = await _http.GetAsync($"api/employees/{id}");

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<EmployeeDto>();
        }

        // ===============================
        // 🔹 CREATE
        // ===============================
        public async Task<bool> CreateEmployee(EmployeeDto dto)
        {
            var response = await _http.PostAsJsonAsync("api/employees", dto);
            return response.IsSuccessStatusCode;
        }

        // ===============================
        // 🔹 UPDATE
        // ===============================
        public async Task<bool> UpdateEmployee(int id, EmployeeDto dto)
        {
            var response = await _http.PutAsJsonAsync($"api/employees/{id}", dto);
            return response.IsSuccessStatusCode;
        }

        // ===============================
        // 🔹 DELETE
        // ===============================
        public async Task<bool> DeleteEmployee(int id)
        {
            var response = await _http.DeleteAsync($"api/employees/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}