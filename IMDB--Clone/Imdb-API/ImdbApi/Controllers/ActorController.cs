using ImdbApi.Models.DB;
using ImdbApi.Models.RequestModel;
using ImdbApi.Services.Interfaces;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;

namespace ImdbApi.Controllers
{
    [Route("actors")]
    [ApiController]
    public class ActorController : ControllerBase
    {
        private readonly IActorService _actorService;
        public ActorController(IActorService actorService)
        {

            _actorService = actorService;
        }
        [HttpGet("")]
        public IActionResult GetActors()
        {
            return Ok(_actorService.Get());

        }
        [HttpGet("{id}")]
        public IActionResult GetActorById([FromRoute] int id)
        {
            return Ok(_actorService.Get(id));
        }
        [HttpPost("")]
        public IActionResult AddActor([FromBody] ActorRequest actorRq)
        {
            var id = _actorService.Create(actorRq);
            return CreatedAtAction(nameof(GetActorById), new { Id = id }, new { Id = id });
        }
        [HttpPut("{id}")]
        public IActionResult UpdateActor([FromBody] ActorRequest actorRq, [FromRoute] int id)
        {
            _actorService.Update(actorRq, id);
            return Ok("Updated Succesfully.");
        }
        [HttpPatch("{id}")]
        public IActionResult UpdatePatch([FromBody] JsonPatchDocument actorPatch, [FromRoute] int id)
        {
            _actorService.UpdatePatch(actorPatch, id);
            return Ok("Updated Succesfully.");
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteActor([FromRoute] int id)
        {
            _actorService.Delete(id);
            return Ok("Deleted Successfully.");
        }

    }
}
