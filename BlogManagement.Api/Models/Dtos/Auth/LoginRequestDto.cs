// File: Models/Dtos/Auth/LoginRequestDto.cs
namespace BlogManagement.Api.Models.Dtos.Auth
{
    public class LoginRequestDto
    {
        public string Username { get; set; } = null!;
        public string Password { get; set; } = null!;
    }
}
