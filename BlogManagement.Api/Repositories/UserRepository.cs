// File: Repositories/UserRepository.cs
using System.Data;
using BlogManagement.Api.Models.Entities;
using BlogManagement.Api.Repositories.Interfaces;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace BlogManagement.Api.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly string _connectionString;

        public UserRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                               ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        }

        private IDbConnection CreateConnection() => new SqlConnection(_connectionString);

        public async Task<int> CreateUserAsync(User user)
        {
            using var conn = CreateConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@Username", user.Username);
            parameters.Add("@PasswordHash", user.PasswordHash);
            parameters.Add("@Role", user.Role);
            parameters.Add("@Email", user.Email);
            parameters.Add("@IsActive", user.IsActive);

            var newId = await conn.ExecuteScalarAsync<int>("dbo.usp_Users_Create", parameters, commandType: CommandType.StoredProcedure);
            return newId;
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            using var conn = CreateConnection();
            var parameters = new { Id = id };

            var user = await conn.QueryFirstOrDefaultAsync<User>("dbo.usp_Users_GetById", parameters, commandType: CommandType.StoredProcedure);
            return user;
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            using var conn = CreateConnection();
            var users = await conn.QueryAsync<User>("dbo.usp_Users_GetAll", commandType: CommandType.StoredProcedure);
            return users;
        }

        public async Task<int> UpdateUserAsync(User user)
        {
            using var conn = CreateConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@Id", user.Id);
            parameters.Add("@Username", user.Username);
            parameters.Add("@Role", user.Role);
            parameters.Add("@Email", user.Email);
            parameters.Add("@IsActive", user.IsActive);

            var rows = await conn.ExecuteScalarAsync<int>("dbo.usp_Users_Update", parameters, commandType: CommandType.StoredProcedure);
            return rows;
        }

        public async Task<int> SoftDeleteUserAsync(int id)
        {
            using var conn = CreateConnection();
            var parameters = new { Id = id };

            var rows = await conn.ExecuteScalarAsync<int>("dbo.usp_Users_Delete", parameters, commandType: CommandType.StoredProcedure);
            return rows;
        }

        public async Task<int> UpdatePasswordAsync(int id, string passwordHash)
        {
            using var conn = CreateConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@Id", id);
            parameters.Add("@PasswordHash", passwordHash);

            var rows = await conn.ExecuteScalarAsync<int>("dbo.usp_Users_UpdatePassword", parameters, commandType: CommandType.StoredProcedure);
            return rows;
        }

        public async Task<User?> GetByUsernameAndPasswordHashAsync(string username, string passwordHash)
        {
            using var conn = CreateConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@Username", username);
            parameters.Add("@PasswordHash", passwordHash);

            var user = await conn.QueryFirstOrDefaultAsync<User>(
                "dbo.usp_Users_GetByUsernameAndPasswordHash",
                parameters,
                commandType: CommandType.StoredProcedure);

            return user;
        }
    }
}
