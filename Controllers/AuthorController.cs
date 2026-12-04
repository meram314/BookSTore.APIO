using BookSTore.APIO.Models;
using BookSTore.APIO.Service.IServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BookSTore.APIO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorController : ControllerBase
    {
        private readonly IAuthorService _authorService;
        public AuthorController(IAuthorService authorService)
        {
            _authorService = authorService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllAuthors()
        {
            var authors = await _authorService.GetAllAuthorsAsync();
            if (authors == null || !authors.Any())
            {
                return NotFound("No authors found.");
            }
            await _authorService.GetAllAuthorsAsync();
            return Ok(authors);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAuthorById(int id)
        {
            var author = await _authorService.GetAuthorByIdAsync(id);
            if (author == null)
            {
                return NotFound($"Author with ID {id} not found.");
            }
            return Ok(author);
        }

        [HttpPost("Add")]
        public async Task<IActionResult> AddAuthor([FromBody] Author author)
        {
            if (author == null)
            {
                return BadRequest("Author data is null.");
            }
            await _authorService.AddAuthorAsync(author);
            return CreatedAtAction(nameof(GetAuthorById), new { id = author.AuthorId }, author);
        }
        [HttpPut("Update")]
        public async Task<IActionResult> UpdateAuthor( int id , [FromBody] Author author)
        {
            var existingAuthor = await _authorService.GetAuthorByIdAsync(author.AuthorId);
            if (existingAuthor == null)
            {
                return NotFound($"Author with ID {author.AuthorId} not found.");
            }
            if (author == null)
            {
                return BadRequest("Author data is null.");
            }
            await _authorService.UpdateAuthorAsync(author);
            return Ok("Author updated successfully.");  
                }
        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> DeleteAuthor(int id)
        {
            var author = await _authorService.GetAuthorByIdAsync(id);
            if (author == null)
            {
                return NotFound($"Author with ID {id} not found.");
            }
            await _authorService.DeleteAuthorAsync(id);
            return Ok("Author deleted successfully.");
        }
    }
}
