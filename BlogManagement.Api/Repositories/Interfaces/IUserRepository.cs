// File: Repositories/Interfaces/IUserRepository.cs
using BlogManagement.Api.Models.Entities;

namespace BlogManagement.Api.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<int> CreateUserAsync(User user);
        Task<User?> GetByIdAsync(int id);
        Task<IEnumerable<User>> GetAllAsync();
        Task<int> UpdateUserAsync(User user);
        Task<int> SoftDeleteUserAsync(int id);
        Task<int> UpdatePasswordAsync(int id, string passwordHash);
        Task<User?> GetByUsernameAndPasswordHashAsync(string username, string passwordHash);
    }
}
