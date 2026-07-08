using HRMS.Application.Features.Dashboard.Handlers;

namespace HRMS.API.Endpoints
{
    public static class DepartmentEndpoints
    {
        public static void MapDepartmentEndpoints(
            this WebApplication app)
        {
            app.MapGet(
                "/api/dashboard/departments",

                async (
                    GetDepartmentDistributionHandler handler) =>
                {
                    var result =
                        await handler.Handle();

                    return Results.Ok(result);
                })

            .WithName(
                "GetDepartmentDistribution")

            .WithSummary(
                "Get department distribution")

            .WithDescription(
                "Returns employee count by department.");
        }
    }
}