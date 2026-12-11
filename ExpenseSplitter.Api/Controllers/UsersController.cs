using ExpenseSplitter.Application.DTOs.User.Request;
using ExpenseSplitter.Application.Interfaces.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseSplitter.Api.Controllers
{
    [ApiController]
    [Route("api/users")]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet("me")]
        public async Task<IActionResult> GetCurrentUser()
        {
            var response = await _userService.GetCurrentUserAsync();

            return Ok(response);
        }

        [HttpPut("me")]
        public async Task<IActionResult> UpdateProfile(
            [FromBody] UpdateUserProfileRequest request)
        {
            var response = await _userService.UpdateProfileAsync(request);

            return Ok(response);
        }
    }
}
