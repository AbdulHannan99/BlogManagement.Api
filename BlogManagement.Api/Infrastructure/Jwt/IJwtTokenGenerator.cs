// File: Infrastructure/Jwt/IJwtTokenGenerator.cs
using BlogManagement.Api.Models.Entities;

namespace BlogManagement.Api.Infrastructure.Jwt
{
    public interface IJwtTokenGenerator
    {
        string GenerateToken(User user);
    }
}
