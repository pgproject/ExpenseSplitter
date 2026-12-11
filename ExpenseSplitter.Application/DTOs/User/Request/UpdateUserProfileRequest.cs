using System.ComponentModel.DataAnnotations;

namespace ExpenseSplitter.Application.DTOs.User.Request
{
    public record UpdateUserProfileRequest([MaxLength(100)]
        string? FirstName,

        [MaxLength(100)]
        string? LastName)
    {
    }
}
