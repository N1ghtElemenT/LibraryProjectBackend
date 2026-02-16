using Books.Application.DTOs.AuthorDTOs;
using Books.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Books.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthorsController(IAuthorService _service) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var authors = await _service.GetAllAsync();
            return Ok(authors);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var author = await _service.GetByIdAsync(id);
            if (author == null)
            {
                return NotFound();
            }
            return Ok(author);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AuthorCreateDto dto)
        {
            var result = await _service.CreateAsync(dto);
            if (result > 0)
            {
                return Ok();
            }
            return BadRequest();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] AuthorCreateDto dto)
        {
            var result = await _service.UpdateAsync(id, dto);
            if (result > 0)
            {
                return Ok();
            }
            return NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.DeleteAsync(id);
            if (result > 0)
            {
                return Ok();
            }
            return NotFound();
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string? name)
        {
            var result = await _service.SearchAsync(name);
            return Ok(result);
        }
    }
}
