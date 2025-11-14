// File: Providers/UserProvider.cs
using BlogManagement.Api.Infrastructure.Security;
using BlogManagement.Api.Models.Dtos.Users;
using BlogManagement.Api.Models.Entities;
using BlogManagement.Api.Providers.Interfaces;
using BlogManagement.Api.Repositories.Interfaces;

namespace BlogManagement.Api.Providers
{
    public class UserProvider : IUserProvider
    {
        private readonly IUserRepository _userRepository;

        public UserProvider(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<UserDto?> GetByIdAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            return user is null ? null : MapToDto(user);
        }

        public async Task<IEnumerable<UserDto>> GetAllAsync()
        {
            var users = await _userRepository.GetAllAsync();
            return users.Select(MapToDto);
        }

        public async Task<UserDto> CreateUserAsync(UserCreateDto dto)
        {
            // Basic role validation
            var role = dto.Role?.Trim();
            if (role is null || (role != "Admin" && role != "Viewer"))
                throw new ArgumentException("Role must be 'Admin' or 'Viewer'.");

            var user = new User
            {
                Username = dto.Username.Trim(),
                PasswordHash = PasswordHasher.HashPassword(dto.Password),
                Role = role,
                Email = dto.Email,
                IsActive = true
            };

            var newId = await _userRepository.CreateUserAsync(user);
            user.Id = newId;
            // CreatedAt will be set by DB; we don't have that value here unless we refetch
            var created = await _userRepository.GetByIdAsync(newId) ?? user;

            return MapToDto(created);
        }

        public async Task<bool> UpdateUserAsync(int id, UserUpdateDto dto)
        {
            var existing = await _userRepository.GetByIdAsync(id);
            if (existing is null)
                return false;

            var role = dto.Role?.Trim();
            if (role is null || (role != "Admin" && role != "Viewer"))
                throw new ArgumentException("Role must be 'Admin' or 'Viewer'.");

            existing.Username = dto.Username.Trim();
            existing.Role = role;
            existing.Email = dto.Email;
            existing.IsActive = dto.IsActive;

            var rows = await _userRepository.UpdateUserAsync(existing);
            return rows > 0;
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            var rows = await _userRepository.SoftDeleteUserAsync(id);
            return rows > 0;
        }

        private static UserDto MapToDto(User user) =>
            new()
            {
                Id = user.Id,
                Username = user.Username,
                Role = user.Role,
                Email = user.Email,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt
            };
    }
}
