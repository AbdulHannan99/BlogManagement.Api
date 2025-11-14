// File: Repositories/BlogRepository.cs
using System.Data;
using BlogManagement.Api.Models.Entities;
using BlogManagement.Api.Repositories.Interfaces;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace BlogManagement.Api.Repositories
{
    public class BlogRepository : IBlogRepository
    {
        private readonly string _connectionString;

        public BlogRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                               ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        }

        private IDbConnection CreateConnection() => new SqlConnection(_connectionString);

        public async Task<int> CreateBlogAsync(Blog blog)
        {
            using var conn = CreateConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@Title", blog.Title);
            parameters.Add("@Content", blog.Content);
            parameters.Add("@AuthorId", blog.AuthorId);
            parameters.Add("@IsPublished", blog.IsPublished);

            var newId = await conn.ExecuteScalarAsync<int>("dbo.usp_Blogs_Create", parameters, commandType: CommandType.StoredProcedure);
            return newId;
        }

        public async Task<Blog?> GetByIdAsync(int id)
        {
            using var conn = CreateConnection();
            var parameters = new { Id = id };

            var blog = await conn.QueryFirstOrDefaultAsync<Blog>(
                "dbo.usp_Blogs_GetById",
                parameters,
                commandType: CommandType.StoredProcedure);

            return blog;
        }

        public async Task<IEnumerable<Blog>> GetAllAsync()
        {
            using var conn = CreateConnection();

            var blogs = await conn.QueryAsync<Blog>("dbo.usp_Blogs_GetAll", commandType: CommandType.StoredProcedure);
            return blogs;
        }

        public async Task<int> UpdateBlogAsync(Blog blog)
        {
            using var conn = CreateConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@Id", blog.Id);
            parameters.Add("@Title", blog.Title);
            parameters.Add("@Content", blog.Content);
            parameters.Add("@IsPublished", blog.IsPublished);

            var rows = await conn.ExecuteScalarAsync<int>("dbo.usp_Blogs_Update", parameters, commandType: CommandType.StoredProcedure);
            return rows;
        }

        public async Task<int> DeleteBlogAsync(int id)
        {
            using var conn = CreateConnection();
            var parameters = new { Id = id };

            var rows = await conn.ExecuteScalarAsync<int>("dbo.usp_Blogs_Delete", parameters, commandType: CommandType.StoredProcedure);
            return rows;
        }
    }
}
