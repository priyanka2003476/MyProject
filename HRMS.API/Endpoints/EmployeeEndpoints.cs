using HRMS.Application.DTOs;
using HRMS.Application.Features.Employees.Commands;
using HRMS.Application.Features.Employees.Handlers;
using HRMS.Application.Features.Employees.Queries;

namespace HRMS.API.Endpoints
{
    public static class EmployeeEndpoints
    {
        public static void MapEmployeeEndpoints(this WebApplication app)
        {
            // ============================
            // GET Employee By Id
            // ============================
            app.MapGet("/api/employees/{id}", async (int id, GetEmployeeByIdHandler handler) =>
            {
                try
                {
                    var query = new GetEmployeeByIdQuery(id);
                    var result = await handler.Handle(query);

                    return Results.Ok(result);
                }
                catch (Exception ex)
                {
                    return Results.NotFound(ex.Message); // 🔥 handled
                }
            })
            .WithName("GetEmployeeById")
            .WithTags("Employees")
            .WithSummary("Get employee details by ID")
            .WithDescription("Fetches employee information based on EmployeeId from the HRMS database")
            .Produces(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound);


            // ============================
            // CREATE Employee
            // ============================
            app.MapPost("/api/employees", async (EmployeeDto dto, CreateEmployeeHandler handler) =>
            {
                try
                {
                    var command = new CreateEmployeeCommand(dto);
                    var result = await handler.Handle(command);

                    return Results.Created($"/api/employees/{result.EmployeeId}", result);
                }
                catch (Exception ex)
                {
                    return Results.BadRequest(ex.Message); // 🔥 handled
                }
            })
            .WithName("CreateEmployee")
            .WithTags("Employees")
            .WithSummary("Create a new employee")
            .WithDescription("Creates a new employee record in the database")
            .Produces(StatusCodes.Status201Created)
            .Produces(StatusCodes.Status400BadRequest);


            // ============================
            // UPDATE Employee
            // ============================
            app.MapPut("/api/employees/{id}", async (int id, EmployeeDto dto, UpdateEmployeeHandler handler) =>
            {
                try
                {
                    if (id != dto.EmployeeId)
                        return Results.BadRequest("EmployeeId mismatch");

                    var command = new UpdateEmployeeCommand(dto);
                    var result = await handler.Handle(command);

                    return result
                        ? Results.Ok("Employee updated successfully")
                        : Results.NotFound($"Employee with ID {id} not found");
                }
                catch (Exception ex)
                {
                    return Results.BadRequest(ex.Message); // 🔥 handled
                }
            })
            .WithName("UpdateEmployee")
            .WithTags("Employees")
            .WithSummary("Update employee details")
            .WithDescription("Updates existing employee data based on EmployeeId")
            .Produces(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status404NotFound);


            // ============================
            // DELETE Employee
            // ============================
            app.MapDelete("/api/employees/{id}", async (int id, DeleteEmployeeHandler handler) =>
            {
                try
                {
                    var command = new DeleteEmployeeCommand(id);
                    var result = await handler.Handle(command);

                    return result
                        ? Results.Ok("Employee deleted successfully")
                        : Results.NotFound($"Employee with ID {id} not found");
                }
                catch (Exception ex)
                {
                    return Results.BadRequest(ex.Message); // 🔥 handled
                }
            })
            .WithName("DeleteEmployee")
            .WithTags("Employees")
            .WithSummary("Delete employee")
            .WithDescription("Deletes employee record based on EmployeeId")
            .Produces(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status404NotFound);

            //get all emmployees
            app.MapGet("/api/employees", async (GetAllEmployeesHandler handler) =>
            {
                try
                {
                    var query = new GetAllEmployeesQuery();
                    var result = await handler.Handle(query);

                    return Results.Ok(result);
                }
                catch (Exception ex)
                {
                    return Results.BadRequest(ex.Message);
                }
            })
.WithName("GetAllEmployees")
.WithTags("Employees")
.WithSummary("Get all employees")
.WithDescription("Fetches all employees from the database");
        }
    }
}