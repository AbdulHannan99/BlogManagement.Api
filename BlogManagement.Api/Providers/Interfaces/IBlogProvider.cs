// File: Providers/Interfaces/IBlogProvider.cs
using BlogManagement.Api.Models.Dtos.Blogs;

namespace BlogManagement.Api.Providers.Interfaces
{
    public interface IBlogProvider
    {
        Task<BlogDto?> GetByIdAsync(int id);
        Task<IEnumerable<BlogDto>> GetAllAsync();
        Task<BlogDto> CreateBlogAsync(int authorId, BlogCreateDto dto);
        Task<bool> UpdateBlogAsync(int id, BlogUpdateDto dto);
        Task<bool> DeleteBlogAsync(int id);
    }
}
