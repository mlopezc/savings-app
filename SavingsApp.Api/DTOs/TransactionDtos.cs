namespace SavingsApp.Api.DTOs;

public record TransactionResponse(Guid Id, string Type, decimal Amount, string Description, DateTime CreatedAtUtc);
public record PagedTransactionsResponse(IReadOnlyList<TransactionResponse> Items, int Page, int PageSize, int TotalCount);
