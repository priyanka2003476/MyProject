using HRMS.Application.Features.Dashboard.Handlers;
using HRMS.Application.Features.Dashboard.Queries;

namespace HRMS.API.Endpoints
{
    public static class DashboardEndpoints
    {
        public static void MapDashboardEndpoints(
            this WebApplication app)
        {
            app.MapGet(
                "/api/dashboard",

                async (
                    int month,
                    int year,
                    GetDashboardHandler handler) =>
                {
                    var query =
                        new GetDashboardQuery
                        {
                            Month = month,
                            Year = year
                        };

                    var result =
                        await handler.Handle(query);

                    return Results.Ok(result);
                })

            .WithName("GetDashboardDataAnalytics")

            .WithSummary(
                "Get dashboard analytics")

            .WithDescription(
                "Returns dashboard data based on selected month and year.");
        }
    }
}