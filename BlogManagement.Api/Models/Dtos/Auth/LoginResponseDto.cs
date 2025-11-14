// File: Models/Dtos/Auth/LoginResponseDto.cs
namespace BlogManagement.Api.Models.Dtos.Auth
{
    public class LoginResponseDto
    {
        public string Token { get; set; } = null!;
        public int UserId { get; set; }
        public string Username { get; set; } = null!;
        public string Role { get; set; } = null!;
        public string? Email { get; set; }
    }
}
