namespace ExpenseSplitter.Application.DTOs.Expense.Response
{
    public record GetExpensesResponse(Guid expenseId,
    string name,
    decimal amount,
    Guid categoryId,
    Guid userIdAdded,
    string? userAddedFirstName,
    string? userAddedLastName,
    string userAddedEmail,
    DateTime date,
    int currency,
    List<ExpenseAllocationResponse> allocations)
    {
    }
}
