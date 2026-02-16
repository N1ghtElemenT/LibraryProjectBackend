using Books.Application.DTOs.BookDTOs;
using Books.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Books.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")] //https://localhost:PORT/api/books
    public class BooksController(IBookService _bookService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var books = await _bookService.GetAllBooksAsync();
            return Ok(books);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBookById(int id)
        {
            var book = await _bookService.GetBookByIdAsync(id);
            return Ok(book);
        }

        [HttpPost]
        public async Task<IActionResult> AddBook([FromBody] BookCreateDto bookDto)
        {
           int? id = await _bookService.CreateBookAsync(bookDto);
            if (id != null)
            {
                return CreatedAtAction(nameof(GetBookById), new {id}, id);
            }
            else
            {
                return BadRequest();
            }
        }

        [HttpGet("paged")]
        public async Task<IActionResult> GetPaged([FromQuery] int pageNum, [FromQuery] int limit)
        {
            var books = await _bookService.GetPagedAsync(pageNum, limit);
            return Ok(books);
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string? title, [FromQuery] string? authorName, [FromQuery] int? year, [FromQuery] int? genreId)
        {
            var result = await _bookService.SearchAsync(title, authorName, year, genreId);
            return Ok(result);
        }
    }
}
