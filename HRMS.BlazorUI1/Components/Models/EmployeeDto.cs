namespace HRMS.BlazorUI1.Components.Models
{
    public class EmployeeDto
    {

            public int EmployeeId { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string Email { get; set; }
            public string? PhoneNumber { get; set; }
            public DateOnly? DateOfBirth { get; set; }
            public DateOnly? JoinDate { get; set; }
            public int? DepartmentId { get; set; }
            public string? Status { get; set; }
        }
    }


