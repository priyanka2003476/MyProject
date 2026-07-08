using HRMS.BlazorUI2.Components;
using HRMS.BlazorUI2.Services;   // 🔥 ADD THIS
using Radzen;

var builder = WebApplication.CreateBuilder(args);

// ===============================
// 🔹 UI Services (Radzen)
// ===============================
builder.Services.AddScoped<DialogService>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<TooltipService>();
builder.Services.AddScoped<ContextMenuService>();

// ===============================
// 🔹 API SERVICE (VERY IMPORTANT)
// ===============================
builder.Services.AddScoped<EmployeeService>();
builder.Services.AddScoped<DashboardService>();

builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri("https://localhost:7014/") // 🔥 CHANGE THIS PORT
});

// ===============================
// 🔹 Blazor Components
// ===============================
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// ===============================
// 🔹 Middleware
// ===============================
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

// ===============================
// 🔹 Routing
// ===============================
app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();