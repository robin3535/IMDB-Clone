using System;
using ImdbApi.Models.DB;
using ImdbApi.Models.RequestModel;
using ImdbApi.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ImdbApi.Controllers
{
    [Route("producers")]
    [ApiController]
    public class ProducerController : ControllerBase
    {
        private readonly IProducerService _producerService;
        public ProducerController(IProducerService producerService)
        {
            _producerService = producerService;
        }
        [HttpGet("")]
        public IActionResult GetProducers()
        {
            return Ok(_producerService.Get());
        }
        [HttpGet("{id}")]
        public IActionResult GetProducerById([FromRoute] int id)
        {
            return Ok(_producerService.Get(id));
        }
        [HttpPost("")]
        public IActionResult AddProducer([FromBody] ProducerRequest producerRq)
        {
            var id = _producerService.Create(producerRq);
            return CreatedAtAction(nameof(GetProducerById), new { Id = id }, new { Id = id });
        }
        [HttpPut("{id}")]
        public IActionResult UpdateProducer([FromBody] ProducerRequest producerRq, [FromRoute] int id)
        {
            _producerService.Update(producerRq, id);
            return Ok("Updated Succesfully.");
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteProducer([FromRoute] int id)
        {
            _producerService.Delete(id);
            return Ok("Deleted Successfully.");
        }
    }
}
