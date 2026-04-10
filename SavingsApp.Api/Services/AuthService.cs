using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SavingsApp.Api.Data;
using SavingsApp.Api.Models;
using SavingsApp.Api.Security;

namespace SavingsApp.Api.Services;

public class AuthService(AppDbContext dbContext, IConfiguration configuration)
{
    public async Task<(User? User, string? Error)> RegisterAsync(string email, string password)
    {
        email = email.Trim().ToLowerInvariant();

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            return (null, "Email and password are required.");
        }

        var exists = await dbContext.Users.AnyAsync(user => user.Email == email);
        if (exists)
        {
            return (null, "A user with that email already exists.");
        }

        var user = new User
        {
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password)
        };

        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync();

        return (user, null);
    }

    public async Task<User?> ValidateCredentialsAsync(string email, string password)
    {
        email = email.Trim().ToLowerInvariant();
        var user = await dbContext.Users.SingleOrDefaultAsync(candidate => candidate.Email == email);

        if (user is null)
        {
            return null;
        }

        return BCrypt.Net.BCrypt.Verify(password, user.PasswordHash) ? user : null;
    }

    public string CreateToken(User user)
    {
        var key = JwtConfiguration.GetKey(configuration);
        var issuer = JwtConfiguration.GetIssuer(configuration);
        var audience = JwtConfiguration.GetAudience(configuration);

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims:
            [
                new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new(JwtRegisteredClaimNames.Email, user.Email),
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Email, user.Email)
            ],
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
