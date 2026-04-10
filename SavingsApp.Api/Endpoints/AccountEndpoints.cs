using System.Security.Claims;
using SavingsApp.Api.DTOs;
using SavingsApp.Api.Services;

namespace SavingsApp.Api.Endpoints;

public static class AccountEndpoints
{
    public static IEndpointRouteBuilder MapAccountEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/accounts").RequireAuthorization();

        group.MapGet("/", async (ClaimsPrincipal user, AccountService accountService) =>
        {
            var userId = user.GetUserId();
            var accounts = await accountService.GetAccountsAsync(userId);
            return Results.Ok(accounts);
        });

        group.MapPost("/", async (ClaimsPrincipal user, CreateAccountRequest request, AccountService accountService) =>
        {
            var userId = user.GetUserId();
            var (account, error) = await accountService.CreateAccountAsync(userId, request.Name, request.Type);

            if (error is not null || account is null)
            {
                return Results.Problem(title: "Account creation failed", detail: error, statusCode: StatusCodes.Status400BadRequest);
            }

            return Results.Created($"/accounts/{account.Id}", account);
        });

        group.MapGet("/{id:guid}", async (ClaimsPrincipal user, Guid id, AccountService accountService) =>
        {
            var userId = user.GetUserId();
            var account = await accountService.GetAccountDetailAsync(userId, id);

            return account is null
                ? Results.Problem(title: "Account not found", detail: "Account not found.", statusCode: StatusCodes.Status404NotFound)
                : Results.Ok(account);
        });

        group.MapPost("/{id:guid}/deposit", async (ClaimsPrincipal user, Guid id, AmountRequest request, AccountService accountService) =>
        {
            var userId = user.GetUserId();
            var (account, error, statusCode) = await accountService.DepositAsync(userId, id, request.Amount, request.Description);

            return error is null && account is not null
                ? Results.Ok(account)
                : Results.Problem(title: "Deposit failed", detail: error, statusCode: statusCode);
        });

        group.MapPost("/{id:guid}/withdraw", async (ClaimsPrincipal user, Guid id, AmountRequest request, AccountService accountService) =>
        {
            var userId = user.GetUserId();
            var (account, error, statusCode) = await accountService.WithdrawAsync(userId, id, request.Amount, request.Description);

            return error is null && account is not null
                ? Results.Ok(account)
                : Results.Problem(title: "Withdrawal failed", detail: error, statusCode: statusCode);
        });

        return app;
    }

    private static Guid GetUserId(this ClaimsPrincipal user)
    {
        var claim = user.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(claim, out var userId) ? userId : Guid.Empty;
    }
}
