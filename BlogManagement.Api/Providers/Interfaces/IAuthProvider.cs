// File: Providers/Interfaces/IAuthProvider.cs
using BlogManagement.Api.Models.Dtos.Auth;

namespace BlogManagement.Api.Providers.Interfaces
{
    public interface IAuthProvider
    {
        Task<LoginResponseDto?> LoginAsync(LoginRequestDto dto);
    }
}
