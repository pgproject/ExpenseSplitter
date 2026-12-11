namespace ExpenseSplitter.Application.DTOs.Expense.Response
{
    public record GroupBalancesResponse(Guid groupId,
    List<UserBalanceResponse> balances)
    {
    }
}
