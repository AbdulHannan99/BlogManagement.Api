// File: Providers/AuthProvider.cs
using BlogManagement.Api.Infrastructure.Jwt;
using BlogManagement.Api.Infrastructure.Security;
using BlogManagement.Api.Models.Dtos.Auth;
using BlogManagement.Api.Providers.Interfaces;
using BlogManagement.Api.Repositories.Interfaces;

namespace BlogManagement.Api.Providers
{
    public class AuthProvider : IAuthProvider
    {
        private readonly IUserRepository _userRepository;
        private readonly IJwtTokenGenerator _tokenGenerator;

        public AuthProvider(IUserRepository userRepository, IJwtTokenGenerator tokenGenerator)
        {
            _userRepository = userRepository;
            _tokenGenerator = tokenGenerator;
        }

        public async Task<LoginResponseDto?> LoginAsync(LoginRequestDto dto)
        {
            var passwordHash = PasswordHasher.HashPassword(dto.Password);
            var user = await _userRepository.GetByUsernameAndPasswordHashAsync(dto.Username, passwordHash);
            if (user is null || !user.IsActive)
                return null;

            var token = _tokenGenerator.GenerateToken(user);

            return new LoginResponseDto
            {
                Token = token,
                UserId = user.Id,
                Username = user.Username,
                Role = user.Role,
                Email = user.Email
            };
        }
    }
}
