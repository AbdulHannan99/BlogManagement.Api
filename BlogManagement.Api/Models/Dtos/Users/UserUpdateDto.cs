// File: Models/Dtos/Users/UserUpdateDto.cs
namespace BlogManagement.Api.Models.Dtos.Users
{
    public class UserUpdateDto
    {
        public string Username { get; set; } = null!;
        public string Role { get; set; } = null!;
        public string? Email { get; set; }
        public bool IsActive { get; set; }
    }
}
