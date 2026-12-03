
using Microsoft.AspNetCore.Identity;
using Microsoft.OpenApi;
using OnlineShop.Api.BackgroundServices;
using OnlineShop.Api.Middleware;
using OnlineShop.Application;
using OnlineShop.Infrastructure;
using OnlineShop.Infrastructure.Identity.Entities;
using OnlineShop.Infrastructure.Identity.Seeding;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();


builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "OnlineShop API",
        Version = "v1"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT access token."
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecuritySchemeReference("Bearer", document),
            new List<string>()
        }
    });
});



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

    //var email = "sohrabloee.b@gmail.com";
    //var userName = "sohrabloee.b@gmail.com";
    //var password = "Be101921@";
    //var firstName = "Behrooz";
    //var lastName = "Sohrabloee";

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
app.UseStaticFiles();

app.MapControllers();

app.Run();
