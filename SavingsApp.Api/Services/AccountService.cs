using Microsoft.EntityFrameworkCore;
using SavingsApp.Api.Data;
using SavingsApp.Api.DTOs;
using SavingsApp.Api.Models;

namespace SavingsApp.Api.Services;

public class AccountService(AppDbContext dbContext)
{
    private static readonly HashSet<string> AllowedTypes = ["Checking", "Savings"];

    public async Task<IReadOnlyList<AccountResponse>> GetAccountsAsync(Guid userId)
    {
        var accounts = await dbContext.Accounts
            .AsNoTracking()
            .Where(account => account.UserId == userId)
            .OrderBy(account => account.Name)
            .Select(account => new AccountResponse(
                account.Id,
                account.Name,
                account.Type,
                account.Currency,
                account.Transactions.Sum(transaction => (decimal?)transaction.Amount) ?? 0m))
            .ToListAsync();

        return accounts;
    }

    public async Task<(AccountDetailResponse? Account, string? Error)> CreateAccountAsync(Guid userId, string name, string type)
    {
        type = NormalizeType(type);

        if (string.IsNullOrWhiteSpace(name))
        {
            return (null, "Account name is required.");
        }

        if (!AllowedTypes.Contains(type))
        {
            return (null, "Account type must be Checking or Savings.");
        }

        var account = new Account
        {
            Name = name.Trim(),
            Type = type,
            UserId = userId
        };

        dbContext.Accounts.Add(account);
        await dbContext.SaveChangesAsync();

        return (new AccountDetailResponse(account.Id, account.Name, account.Type, account.Currency, 0m), null);
    }

    public async Task<AccountDetailResponse?> GetAccountDetailAsync(Guid userId, Guid accountId)
    {
        return await dbContext.Accounts
            .AsNoTracking()
            .Where(account => account.UserId == userId && account.Id == accountId)
            .Select(account => new AccountDetailResponse(
                account.Id,
                account.Name,
                account.Type,
                account.Currency,
                account.Transactions.Sum(transaction => (decimal?)transaction.Amount) ?? 0m))
            .SingleOrDefaultAsync();
    }

    public async Task<(AccountDetailResponse? Account, string? Error, int StatusCode)> DepositAsync(Guid userId, Guid accountId, decimal amount, string? description)
    {
        if (amount <= 0)
        {
            return (null, "Deposit amount must be greater than zero.", StatusCodes.Status400BadRequest);
        }

        var account = await dbContext.Accounts
            .AsNoTracking()
            .SingleOrDefaultAsync(candidate => candidate.UserId == userId && candidate.Id == accountId);

        if (account is null)
        {
            return (null, "Account not found.", StatusCodes.Status404NotFound);
        }

        dbContext.Transactions.Add(new Transaction
        {
            AccountId = account.Id,
            Type = "Deposit",
            Amount = decimal.Round(amount, 2),
            Description = string.IsNullOrWhiteSpace(description) ? "Deposit" : description.Trim()
        });

        await dbContext.SaveChangesAsync();
        var updatedAccount = await GetAccountDetailAsync(userId, accountId);
        return (updatedAccount, null, StatusCodes.Status200OK);
    }

    public async Task<(AccountDetailResponse? Account, string? Error, int StatusCode)> WithdrawAsync(Guid userId, Guid accountId, decimal amount, string? description)
    {
        if (amount <= 0)
        {
            return (null, "Withdrawal amount must be greater than zero.", StatusCodes.Status400BadRequest);
        }

        var account = await dbContext.Accounts
            .AsNoTracking()
            .Where(candidate => candidate.UserId == userId && candidate.Id == accountId)
            .Select(candidate => new
            {
                candidate.Id,
                Balance = candidate.Transactions.Sum(transaction => (decimal?)transaction.Amount) ?? 0m
            })
            .SingleOrDefaultAsync();

        if (account is null)
        {
            return (null, "Account not found.", StatusCodes.Status404NotFound);
        }

        var roundedAmount = decimal.Round(amount, 2);
        var balance = account.Balance;

        if (balance - roundedAmount < 0)
        {
            return (null, "Insufficient funds.", StatusCodes.Status400BadRequest);
        }

        dbContext.Transactions.Add(new Transaction
        {
            AccountId = account.Id,
            Type = "Withdrawal",
            Amount = -roundedAmount,
            Description = string.IsNullOrWhiteSpace(description) ? "Withdrawal" : description.Trim()
        });

        await dbContext.SaveChangesAsync();
        var updatedAccount = await GetAccountDetailAsync(userId, accountId);
        return (updatedAccount, null, StatusCodes.Status200OK);
    }

    private static string NormalizeType(string type)
    {
        type = type.Trim().ToLowerInvariant();
        return type switch
        {
            "checking" => "Checking",
            "savings" => "Savings",
            _ => type
        };
    }
}
