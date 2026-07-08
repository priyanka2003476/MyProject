namespace HRMS.BlazorUI2.Models
{
    public class DashboardDto
    {
        public int TotalEmployees { get; set; }

        public int PresentEmployees { get; set; }

        public int AbsentEmployees { get; set; }

        public int LeaveEmployees { get; set; }

        public int WFHEmployees { get; set; }

        public int SelectedMonth { get; set; }

        public int SelectedYear { get; set; }

        public string MonthName { get; set; } =
            string.Empty;
    }
}