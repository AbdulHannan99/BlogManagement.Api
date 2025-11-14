// File: Models/Dtos/Users/UserCreateDto.cs
namespace BlogManagement.Api.Models.Dtos.Users
{
    public class UserCreateDto
    {
        public string Username { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string Role { get; set; } = null!; // "Admin" or "Viewer"
        public string? Email { get; set; }
    }
}
