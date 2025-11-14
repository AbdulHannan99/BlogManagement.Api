// File: Infrastructure/Security/PasswordHasher.cs
using System.Security.Cryptography;
using System.Text;

namespace BlogManagement.Api.Infrastructure.Security
{
    public static class PasswordHasher
    {
        public static string HashPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Password cannot be empty.", nameof(password));

            using var sha = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hashBytes = sha.ComputeHash(bytes);
            return Convert.ToHexString(hashBytes); // .NET 5+ - hex string
        }
    }
}
