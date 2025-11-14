// File: Providers/BlogProvider.cs
using BlogManagement.Api.Models.Dtos.Blogs;
using BlogManagement.Api.Models.Entities;
using BlogManagement.Api.Providers.Interfaces;
using BlogManagement.Api.Repositories.Interfaces;

namespace BlogManagement.Api.Providers
{
    public class BlogProvider : IBlogProvider
    {
        private readonly IBlogRepository _blogRepository;

        public BlogProvider(IBlogRepository blogRepository)
        {
            _blogRepository = blogRepository;
        }

        public async Task<BlogDto?> GetByIdAsync(int id)
        {
            var blog = await _blogRepository.GetByIdAsync(id);
            return blog is null ? null : MapToDto(blog);
        }

        public async Task<IEnumerable<BlogDto>> GetAllAsync()
        {
            var blogs = await _blogRepository.GetAllAsync();
            return blogs.Select(MapToDto);
        }

        public async Task<BlogDto> CreateBlogAsync(int authorId, BlogCreateDto dto)
        {
            var blog = new Blog
            {
                Title = dto.Title.Trim(),
                Content = dto.Content,
                AuthorId = authorId,
                IsPublished = dto.IsPublished
            };

            var newId = await _blogRepository.CreateBlogAsync(blog);
            var created = await _blogRepository.GetByIdAsync(newId) ?? blog;
            created.Id = newId;

            return MapToDto(created);
        }

        public async Task<bool> UpdateBlogAsync(int id, BlogUpdateDto dto)
        {
            var existing = await _blogRepository.GetByIdAsync(id);
            if (existing is null)
                return false;

            existing.Title = dto.Title.Trim();
            existing.Content = dto.Content;
            existing.IsPublished = dto.IsPublished;

            var rows = await _blogRepository.UpdateBlogAsync(existing);
            return rows > 0;
        }

        public async Task<bool> DeleteBlogAsync(int id)
        {
            var rows = await _blogRepository.DeleteBlogAsync(id);
            return rows > 0;
        }

        private static BlogDto MapToDto(Blog blog) =>
            new()
            {
                Id = blog.Id,
                Title = blog.Title,
                Content = blog.Content,
                AuthorId = blog.AuthorId,
                AuthorUsername = blog.AuthorUsername,
                IsPublished = blog.IsPublished,
                CreatedAt = blog.CreatedAt,
                UpdatedAt = blog.UpdatedAt
            };
    }
}
