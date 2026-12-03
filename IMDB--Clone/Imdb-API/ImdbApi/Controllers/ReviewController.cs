using System;
using ImdbApi.Models.DB;
using ImdbApi.Models.RequestModel;
using ImdbApi.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ImdbApi.Controllers
{
    [Route("movies/{movieId}/reviews")]
    [ApiController]
    public class ReviewController : ControllerBase
    {
        private readonly IReviewService _reviewService;
        public ReviewController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }
        [HttpGet("")]
        public IActionResult GetReviewsByMovieId(int movieId)
        {
            return Ok(_reviewService.GetReviewsByMovieId(movieId));
        }
        [HttpGet("~/reviews/{id}")]
        public IActionResult GetReviewById([FromRoute] int id)
        {
            return Ok(_reviewService.Get(id));
        }
        [HttpPost("")]
        public IActionResult AddReview([FromBody] ReviewRequest reviewRq, int movieId)
        {
            var id = _reviewService.Create(reviewRq, movieId);
            return CreatedAtAction(nameof(GetReviewById), new { Id = id }, new { Id = id });
        }
        [HttpPut("~/reviews/{id}")]
        public IActionResult UpdateReview([FromBody] ReviewRequest reviewRq, [FromRoute] int id)
        {
            _reviewService.Update(reviewRq, id);
            return Ok("Updated Succesfully.");
        }
        [HttpDelete("~/reviews/{id}")]
        public IActionResult DeleteReview([FromRoute] int id)
        {
            _reviewService.Delete(id);
            return Ok("Deleted Successfully.");
        }
    }
}
