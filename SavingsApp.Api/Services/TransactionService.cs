using Microsoft.EntityFrameworkCore;
using SavingsApp.Api.Data;
using SavingsApp.Api.DTOs;

namespace SavingsApp.Api.Services;

public class TransactionService(AppDbContext dbContext)
{
    public async Task<(PagedTransactionsResponse? Response, string? Error, int StatusCode)> GetTransactionsAsync(
        Guid userId,
        Guid accountId,
        int page,
        int pageSize)
    {
        if (page < 1 || pageSize < 1)
        {
            return (null, "Page and page size must be greater than zero.", StatusCodes.Status400BadRequest);
        }

        var accountExists = await dbContext.Accounts
            .AnyAsync(account => account.UserId == userId && account.Id == accountId);

        if (!accountExists)
        {
            return (null, "Account not found.", StatusCodes.Status404NotFound);
        }

        var query = dbContext.Transactions
            .AsNoTracking()
            .Where(transaction => transaction.AccountId == accountId)
            .OrderByDescending(transaction => transaction.CreatedAtUtc);

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(transaction => new TransactionResponse(
                transaction.Id,
                transaction.Type,
                transaction.Amount,
                transaction.Description,
                transaction.CreatedAtUtc))
            .ToListAsync();

        return (new PagedTransactionsResponse(items, page, pageSize, totalCount), null, StatusCodes.Status200OK);
    }
}
