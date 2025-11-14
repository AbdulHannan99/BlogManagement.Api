// File: Models/Dtos/Auth/CurrentUserDto.cs
namespace BlogManagement.Api.Models.Dtos.Auth
{
    public class CurrentUserDto
    {
        public int UserId { get; set; }
        public string Username { get; set; } = null!;
        public string Role { get; set; } = null!;
    }
}
