namespace ExpenseSplitter.Application.DTOs.User.Response
{
    public record GetCurrentUserResponse(
        Guid userId,
        string email,
        int Role,
        string? firstName,
        string? lastName,
        bool GoogleConnected)
    {
    }
}
