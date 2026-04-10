using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SavingsApp.Api.Data;
using SavingsApp.Api.Endpoints;
using SavingsApp.Api.Models;
using SavingsApp.Api.Security;
using SavingsApp.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=savingsapp.db"));

builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<AccountService>();
builder.Services.AddScoped<TransactionService>();

var jwtKey = JwtConfiguration.GetKey(builder.Configuration);
var jwtIssuer = JwtConfiguration.GetIssuer(builder.Configuration);
var jwtAudience = JwtConfiguration.GetAudience(builder.Configuration);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins(builder.Configuration["Frontend:Origin"] ?? "http://localhost:3000")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseExceptionHandler();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/", () => Results.Ok(new { message = "Savings API is running." }));
app.MapAuthEndpoints();
app.MapAccountEndpoints();
app.MapTransactionEndpoints();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await dbContext.Database.EnsureCreatedAsync();
    await SeedDemoDataAsync(dbContext);
}

app.Run();

static async Task SeedDemoDataAsync(AppDbContext dbContext)
{
    if (await dbContext.Users.AnyAsync())
    {
        return;
    }

    var demoUser = new User
    {
        Email = "demo@example.com",
        PasswordHash = BCrypt.Net.BCrypt.HashPassword("demo1234")
    };

    var checking = new Account
    {
        Name = "Demo Checking",
        Type = "Checking",
        User = demoUser
    };

    var savings = new Account
    {
        Name = "Demo Savings",
        Type = "Savings",
        User = demoUser
    };

    checking.Transactions.AddRange(
    [
        new Transaction { Type = "Deposit", Amount = 1200m, Description = "Initial funding", CreatedAtUtc = DateTime.UtcNow.AddDays(-10) },
        new Transaction { Type = "Withdrawal", Amount = -85.50m, Description = "Groceries", CreatedAtUtc = DateTime.UtcNow.AddDays(-8) },
        new Transaction { Type = "Deposit", Amount = 250m, Description = "Side income", CreatedAtUtc = DateTime.UtcNow.AddDays(-6) },
        new Transaction { Type = "Withdrawal", Amount = -45m, Description = "Utilities", CreatedAtUtc = DateTime.UtcNow.AddDays(-4) },
        new Transaction { Type = "Withdrawal", Amount = -120m, Description = "Dining", CreatedAtUtc = DateTime.UtcNow.AddDays(-2) }
    ]);

    savings.Transactions.AddRange(
    [
        new Transaction { Type = "Deposit", Amount = 3000m, Description = "Opening transfer", CreatedAtUtc = DateTime.UtcNow.AddDays(-12) },
        new Transaction { Type = "Deposit", Amount = 400m, Description = "Monthly savings", CreatedAtUtc = DateTime.UtcNow.AddDays(-9) },
        new Transaction { Type = "Withdrawal", Amount = -150m, Description = "Car maintenance", CreatedAtUtc = DateTime.UtcNow.AddDays(-7) },
        new Transaction { Type = "Deposit", Amount = 275m, Description = "Refund", CreatedAtUtc = DateTime.UtcNow.AddDays(-5) },
        new Transaction { Type = "Deposit", Amount = 325m, Description = "Round-up transfer", CreatedAtUtc = DateTime.UtcNow.AddDays(-1) }
    ]);

    dbContext.Users.Add(demoUser);
    await dbContext.SaveChangesAsync();
}
