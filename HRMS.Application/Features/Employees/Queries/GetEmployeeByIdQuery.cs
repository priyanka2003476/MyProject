namespace HRMS.Application.Features.Employees.Queries
{
    public class GetEmployeeByIdQuery
    {
        public int EmployeeId { get; set; }

        public GetEmployeeByIdQuery(int employeeId)
        {
            EmployeeId = employeeId;
        }
    }
}