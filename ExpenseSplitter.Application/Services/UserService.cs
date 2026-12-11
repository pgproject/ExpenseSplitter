using ExpenseSplitter.Application.DTOs.User.Request;
using ExpenseSplitter.Application.DTOs.User.Response;
using ExpenseSplitter.Application.Interfaces.Authentication;
using ExpenseSplitter.Application.Interfaces.Users;

namespace ExpenseSplitter.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly IAuthService _authService;
        public UserService(
            IUserRepository userRepository,
            ICurrentUserService currentUserService,
            IAuthService authService)
        {
            _userRepository = userRepository;
            _currentUserService = currentUserService;
            _authService = authService;
        }

        public async Task<GetCurrentUserResponse> GetCurrentUserAsync()
        {
            var user = await _userRepository.FindByIdAsync(
                _currentUserService.UserId);

            if (user == null)
                throw new UnauthorizedAccessException("User not found.");

            var googleConnected = await _authService.HasGoogleAccountAsync(user.Id);

            return new GetCurrentUserResponse(
                user.Id,
                user.Email,
                (int)user.Role,
                user.FirstName,
                user.LastName,
                googleConnected
            );
        }

        public async Task<GetCurrentUserResponse> UpdateProfileAsync(
            UpdateUserProfileRequest request)
        {
            var user = await _userRepository.FindByIdAsync(
                _currentUserService.UserId);

            if (user == null)
                throw new UnauthorizedAccessException("User not found.");

            user.FirstName = NormalizeName(request.FirstName);
            user.LastName = NormalizeName(request.LastName);

            await _userRepository.SaveChangesAsync();

            return await GetCurrentUserAsync();
        }

        private static string? NormalizeName(string? value)
        {
            var normalized = value?.Trim();

            return string.IsNullOrWhiteSpace(normalized)
                ? null
                : normalized;
        }
    }
}
