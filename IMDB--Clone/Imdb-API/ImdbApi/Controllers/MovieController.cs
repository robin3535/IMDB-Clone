using System;
using Firebase.Storage;
using System.Threading.Tasks;
using ImdbApi.Models.RequestModel;
using ImdbApi.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ImdbApi.Common;

namespace ImdbApi.Controllers
{
    [Route("movies")]
    [ApiController]
    public class MovieController : ControllerBase
    {
        private readonly IMovieService _movieService;
        private readonly IActorService _actorService;

        public MovieController(IMovieService movieService, IActorService actorService)
        {
            _movieService = movieService;
            _actorService = actorService;
        }
        [HttpGet("")]
        public IActionResult GetMovies([FromQuery] MovieQueryFilter filter)
        {
            return Ok(_movieService.Get(filter));

        }
        [HttpGet("{id}")]
        public IActionResult GetMovieById([FromRoute] int id)
        {
            return Ok(_movieService.Get(id));
        }
        [HttpGet("{movieId}/actors")]
        public IActionResult GetActorsByMovieId([FromRoute] int movieId)
        {
            return Ok(_actorService.GetActorByMovieId(movieId));
        }
        [HttpPost("")]
        public IActionResult AddMovie([FromBody] MovieRequest rmovie)
        {
            var id = _movieService.Create(rmovie);
            return CreatedAtAction(nameof(GetMovieById), new { Id = id }, new { Id = id });
        }
        [HttpPut("{id}")]
        public IActionResult UpdateMovie([FromBody] MovieRequest movie, [FromRoute] int id)
        {
            _movieService.Update(movie, id);
            return Ok("Updated Succesfully.");
        }
        [HttpPost("upload/{name}")]
        public async Task<IActionResult> UploadFile(IFormFile file, [FromRoute] string name)
        {
            DateTime date = new DateTime();
            var fileName = name + "/" + date.Day + "-" + date.Month + "-" + date.Year + "-" + date.Second + "-img";
            if (file == null || file.Length == 0)
                return Content("file not selected");
            var task = await new FirebaseStorage("bootcamp-d5ab1.appspot.com")
                    .Child("CoverImage")
                    .Child(fileName + ".jpg")
                    .PutAsync(file.OpenReadStream());
            return Ok(task);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteMovie([FromRoute] int id)
        {
            _movieService.Delete(id);
            return Ok("Deleted Successfully.");
        }

        [HttpGet("{movieId}/recommendation")]
        public IActionResult RecommendMovies([FromRoute] int movieId, [FromQuery] int limit = 5)
        {
            return Ok(_movieService.RecommendMovies(movieId, limit));
        }
        // [HttpGet("Search")]
        // public IActionResult SearchMovie([FromQuery] string name, [FromQuery] string genre)
        // {
        //     var result = _movieService.Get();
        //     if(String.IsNullOrEmpty(name) && String.IsNullOrEmpty(genre))
        //     {
        //         return BadRequest("Please provide search value");
        //     }
        //     if (!String.IsNullOrEmpty(name))
        //     {
        //         result = result.Where(m => m.Name == name); 
        //     }
        //     if (!String.IsNullOrEmpty(genre))
        //     {
        //         result = result.Where(m => m.Name == name);
        //     }
        //     return Ok(result);
        // }
    }
}
