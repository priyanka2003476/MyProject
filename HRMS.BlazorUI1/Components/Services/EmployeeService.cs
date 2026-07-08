using HRMS.BlazorUI1.Components.Models;
using System.Net.Http.Json;

public class EmployeeService
{
    private readonly HttpClient _http;

    public EmployeeService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<EmployeeDto>> GetEmployees()
    {
        return await _http.GetFromJsonAsync<List<EmployeeDto>>("api/employees");
    }

    public async Task<EmployeeDto> GetEmployeeById(int id)
    {
        return await _http.GetFromJsonAsync<EmployeeDto>($"api/employees/{id}");
    }

    public async Task CreateEmployee(EmployeeDto employee)
    {
        await _http.PostAsJsonAsync("api/employees", employee);
    }

    public async Task UpdateEmployee(EmployeeDto employee)
    {
        await _http.PutAsJsonAsync("api/employees", employee);
    }

    public async Task DeleteEmployee(int id)
    {
        await _http.DeleteAsync($"api/employees/{id}");
    }
}