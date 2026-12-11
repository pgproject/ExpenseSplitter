namespace ExpenseSplitter.Application.DTOs.Expense.Response
{
    public record UserBalanceResponse(Guid userId,
        decimal paid,
        decimal owed,
        decimal balance,
        int currency,
        string? firstName,
        string? lastName,
        string email)
    {
    }
}
