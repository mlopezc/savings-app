using SavingsApp.Api.DTOs;
using SavingsApp.Api.Services;

namespace SavingsApp.Api.Endpoints;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/auth");

        group.MapPost("/register", async (RegisterRequest request, AuthService authService) =>
        {
            var (user, error) = await authService.RegisterAsync(request.Email, request.Password);
            if (error is not null || user is null)
            {
                return Results.Problem(title: "Registration failed", detail: error, statusCode: StatusCodes.Status400BadRequest);
            }

            var token = authService.CreateToken(user);
            return Results.Ok(new AuthResponse(token, user.Email));
        });

        group.MapPost("/login", async (LoginRequest request, AuthService authService) =>
        {
            var user = await authService.ValidateCredentialsAsync(request.Email, request.Password);
            if (user is null)
            {
                return Results.Problem(title: "Login failed", detail: "Invalid email or password.", statusCode: StatusCodes.Status401Unauthorized);
            }

            var token = authService.CreateToken(user);
            return Results.Ok(new AuthResponse(token, user.Email));
        });

        return app;
    }
}
