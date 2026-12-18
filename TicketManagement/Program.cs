using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using TicketManagement.Data;
using TicketManagement.Services;

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter());
    });

// Database
builder.Services.AddDbContext<ApplicationDbContext>(
    options =>
    {
        options.UseSqlite(
            builder.Configuration.GetConnectionString(
                "DefaultConnection"));
    });

// Dependency Injection
builder.Services.AddScoped<ITicketService, TicketService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Default MVC route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Tickets}/{action=List}/{id?}");

// API routes
app.MapControllers();

app.Run();