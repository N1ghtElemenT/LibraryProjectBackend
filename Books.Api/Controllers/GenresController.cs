using Books.Application.DTOs.GenreDTOs;
using Books.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Books.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GenresController(IGenreService _service) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var genres = await _service.GetAllAsync();
            return Ok(genres);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var genre = await _service.GetByIdAsync(id);
            if (genre == null)
            {
                return NotFound();
            }
            return Ok(genre);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] GenreCreateDto dto)
        {
            var result = await _service.CreateAsync(dto);
            if (result > 0)
            {
                return Ok();
            }
            return BadRequest();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] GenreCreateDto dto)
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
        public async Task<IActionResult> Search([FromQuery] string? title)
        {
            var result = await _service.SearchAsync(title);
            return Ok(result);
        }
    }
}
