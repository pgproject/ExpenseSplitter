namespace ExpenseSplitter.Application.DTOs.Expense.Response
{
    public record ExpenseParticipantResponse(Guid userId,
        string? firstName,
        string? lastName,
        string email,
        decimal share)
    {
    }
}
