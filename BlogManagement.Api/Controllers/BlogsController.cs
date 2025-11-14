// File: Controllers/BlogsController.cs
using System.Security.Claims;
using BlogManagement.Api.Models.Dtos.Blogs;
using BlogManagement.Api.Providers.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlogManagement.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,Viewer")]
    public class BlogsController : ControllerBase
    {
        private readonly IBlogProvider _blogProvider;

        public BlogsController(IBlogProvider blogProvider)
        {
            _blogProvider = blogProvider;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var blogs = await _blogProvider.GetAllAsync();
            return Ok(blogs);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var blog = await _blogProvider.GetByIdAsync(id);
            if (blog is null)
                return NotFound();

            return Ok(blog);
        }

        // Admin-only actions
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] BlogCreateDto dto)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userIdClaim is null)
                return Unauthorized();

            var authorId = int.Parse(userIdClaim);
            var created = await _blogProvider.CreateBlogAsync(authorId, dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] BlogUpdateDto dto)
        {
            var success = await _blogProvider.UpdateBlogAsync(id, dto);
            if (!success)
                return NotFound();

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _blogProvider.DeleteBlogAsync(id);
            if (!success)
                return NotFound();

            return NoContent();
        }
    }
}
