// File: Repositories/Interfaces/IBlogRepository.cs
using BlogManagement.Api.Models.Entities;

namespace BlogManagement.Api.Repositories.Interfaces
{
    public interface IBlogRepository
    {
        Task<int> CreateBlogAsync(Blog blog);
        Task<Blog?> GetByIdAsync(int id);
        Task<IEnumerable<Blog>> GetAllAsync();
        Task<int> UpdateBlogAsync(Blog blog);
        Task<int> DeleteBlogAsync(int id);
    }
}
