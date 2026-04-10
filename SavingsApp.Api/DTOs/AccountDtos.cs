namespace SavingsApp.Api.DTOs;

public record CreateAccountRequest(string Name, string Type);
public record AccountResponse(Guid Id, string Name, string Type, string Currency, decimal Balance);
public record AccountDetailResponse(Guid Id, string Name, string Type, string Currency, decimal Balance);
public record AmountRequest(decimal Amount, string? Description);
