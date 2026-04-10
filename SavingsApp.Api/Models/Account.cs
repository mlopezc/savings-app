namespace SavingsApp.Api.Models;

public class Account
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Currency { get; set; } = "USD";
    public Guid UserId { get; set; }
    public User? User { get; set; }
    public List<Transaction> Transactions { get; set; } = [];
}
