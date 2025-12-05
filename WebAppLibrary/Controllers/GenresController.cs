using Microsoft.AspNetCore.Mvc;
using WebAppLibrary.src.Library.Application.Services.Interface;
using WebAppLibrary.src.Library.Domain.DTOs;
using static WebAppLibrary.src.Library.Domain.Requests.GenreRequest;

namespace WebAppLibrary.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class GenresController : ControllerBase
    {
        private readonly IGenreService _genreService;

        public GenresController(IGenreService genreService)
        {
            _genreService = genreService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<GenreDto>>> GetAll()
        {
            var genres = await _genreService.GetAllAsync();
            return Ok(genres);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<GenreDto>> GetById(int id)
        {
            var genre = await _genreService.GetByIdAsync(id);
            if (genre == null) return NotFound();
            return Ok(genre);
        }

        [HttpPost]
        public async Task<ActionResult<GenreDto>> Create([FromBody] CreateGenreRequest request)
        {
            var genre = await _genreService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = genre.Id }, genre);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<GenreDto>> Update( [FromBody] UpdateGenreRequest request)
        {
            var genre = await _genreService.UpdateAsync(request);
            if (genre == null) return NotFound();
            return Ok(genre);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _genreService.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }

}
