using System;
using ImdbApi.Models.DB;
using ImdbApi.Models.RequestModel;
using ImdbApi.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ImdbApi.Controllers
{
    [Route("genres")]
    [ApiController]
    public class GenreController : ControllerBase
    {
        private readonly IGenreService _genreService;
        public GenreController(IGenreService genreService)
        {
            _genreService = genreService;
        }
        [HttpGet("")]
        public IActionResult GetGenres()
        {
            return Ok(_genreService.Get());
        }
        [HttpGet("{id}")]
        public IActionResult GetGenreById([FromRoute] int id)
        {
            return Ok(_genreService.Get(id));
        }
        [HttpPost("")]
        public IActionResult AddGenre([FromBody] GenreRequest genreRq)
        {
            var id = _genreService.Create(genreRq);
            return CreatedAtAction(nameof(GetGenreById), new { Id = id }, new { Id = id });
        }
        [HttpPut("{id}")]
        public IActionResult UpdateGenre([FromBody] GenreRequest genreRq, [FromRoute] int id)
        {
            _genreService.Update(genreRq, id);
            return Ok("Updated Succesfully.");
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteGenre([FromRoute] int id)
        {
            _genreService.Delete(id);
            return Ok("Deleted Successfully.");
        }
    }
}
