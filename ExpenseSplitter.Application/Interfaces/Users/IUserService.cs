using ExpenseSplitter.Application.DTOs.User.Request;
using ExpenseSplitter.Application.DTOs.User.Response;

namespace ExpenseSplitter.Application.Interfaces.Users
{
    public interface IUserService
    {
        Task<GetCurrentUserResponse> GetCurrentUserAsync();
        Task<GetCurrentUserResponse> UpdateProfileAsync(UpdateUserProfileRequest request);
    }
}
