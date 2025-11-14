// File: Providers/Interfaces/IUserProvider.cs
using BlogManagement.Api.Models.Dtos.Users;

namespace BlogManagement.Api.Providers.Interfaces
{
    public interface IUserProvider
    {
        Task<UserDto?> GetByIdAsync(int id);
        Task<IEnumerable<UserDto>> GetAllAsync();
        Task<UserDto> CreateUserAsync(UserCreateDto dto);
        Task<bool> UpdateUserAsync(int id, UserUpdateDto dto);
        Task<bool> DeleteUserAsync(int id);
    }
}
