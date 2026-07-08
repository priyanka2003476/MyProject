using HRMS.API.Endpoints;

using HRMS.Infrastructure;
using HRMS.Infrastructure.Data;

using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


// ✅ 1. Add Database Connection (DbContext)

builder.Services.AddDbContext<HrmsDbContext>(options =>

    options.UseSqlServer(
        builder.Configuration.GetConnectionString(
            "DefaultConnection")));


// ✅ 2. Add Swagger Services

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();


// ✅ 3. Register All Repositories + Handlers
// This comes from DependencyInjection.cs

builder.Services.AddInfrastructure();


// ✅ 4. Build Application

var app = builder.Build();


// ✅ 5. Enable Swagger UI

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint(
            "/swagger/v1/swagger.json",
            "HRMS API V1");

        // Opens Swagger at root URL

        c.RoutePrefix = string.Empty;
    });
}


// ✅ 6. Middleware

app.UseHttpsRedirection();


// ✅ 7. Map API Endpoints

// Employee APIs

app.MapEmployeeEndpoints();


// Dashboard APIs

app.MapDashboardEndpoints();
app.MapDepartmentEndpoints();


// ✅ 8. Run Application

app.Run();