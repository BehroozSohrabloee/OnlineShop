
using Microsoft.AspNetCore.Identity;
using OnlineShop.Api.BackgroundServices;
using OnlineShop.Api.Middleware;
using OnlineShop.Application;
using OnlineShop.Infrastructure;
using OnlineShop.Infrastructure.Identity.Entities;
using OnlineShop.Infrastructure.Identity.Seeding;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactApp", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddHostedService<OrderExpirationBackgroundService>();

var app = builder.Build();


// Seed Roles and Initial SuperAdmin
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    var roleManager = services.GetRequiredService<RoleManager<IdentityRole<Guid>>>();

    var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

    await RoleSeeder.SeedAsync(roleManager);

    var adminConfiguration = builder.Configuration.GetSection("SuperAdmin");

    var email = adminConfiguration["Email"];
    var userName = adminConfiguration["UserName"];
    var password = adminConfiguration["Password"];
    var firstName = adminConfiguration["FirstName"] ?? string.Empty;
    var lastName = adminConfiguration["LastName"] ?? string.Empty;

    await SuperAdminSeeder.SeedAsync(userManager, email ?? string.Empty, userName ?? string.Empty, password ?? string.Empty, firstName, lastName);
}




app.UseCors("ReactApp");


// Global Exception Handling
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
