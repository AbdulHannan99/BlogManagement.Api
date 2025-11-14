// File: Models/Dtos/Blogs/BlogCreateDto.cs
namespace BlogManagement.Api.Models.Dtos.Blogs
{
    public class BlogCreateDto
    {
        public string Title { get; set; } = null!;
        public string Content { get; set; } = null!;
        public bool IsPublished { get; set; } = true;
    }
}
