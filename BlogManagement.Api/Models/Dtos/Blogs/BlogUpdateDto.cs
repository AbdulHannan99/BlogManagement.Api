// File: Models/Dtos/Blogs/BlogUpdateDto.cs
namespace BlogManagement.Api.Models.Dtos.Blogs
{
    public class BlogUpdateDto
    {
        public string Title { get; set; } = null!;
        public string Content { get; set; } = null!;
        public bool IsPublished { get; set; }
    }
}
