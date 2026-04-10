using System.Security.Claims;
using SavingsApp.Api.Services;

namespace SavingsApp.Api.Endpoints;

public static class TransactionEndpoints
{
    public static IEndpointRouteBuilder MapTransactionEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/accounts").RequireAuthorization();

        group.MapGet("/{id:guid}/transactions", async (
            ClaimsPrincipal user,
            Guid id,
            int? page,
            int? pageSize,
            TransactionService transactionService) =>
        {
            var userId = user.GetUserId();
            var (response, error, statusCode) = await transactionService.GetTransactionsAsync(
                userId,
                id,
                page ?? 1,
                pageSize ?? 10);

            return error is null && response is not null
                ? Results.Ok(response)
                : Results.Problem(title: "Transaction query failed", detail: error, statusCode: statusCode);
        });

        return app;
    }

    private static Guid GetUserId(this ClaimsPrincipal user)
    {
        var claim = user.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(claim, out var userId) ? userId : Guid.Empty;
    }
}
