using Microsoft.AspNetCore.Mvc;
using MyMediator.Interfaces;
using MyMediator.Types;
using Pizdec.CQRS.DTO;
using Pizdec.CQRS.Command;
using Microsoft.AspNetCore.Components.Forms;

namespace Pizdec.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApplicationController : Controller
    {

        private readonly IMediator _mediator;
        public ApplicationController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("personal")]

        public async Task<ActionResult> PostPersonal(ApplicationDTO application)
        {
            var command = new PostPersonalCommand() { Application = application };
            await _mediator.SendAsync(command);
            return Ok();
        }
        [HttpPost("group")]
        public async Task<ActionResult> PostGroup(ApplicationDTO application)
        {
            var command = new PostGroupCommand() { Application = application };
            await _mediator.SendAsync(command);
            return Ok();
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<ApplicationDTO>> GetId(int id)
        {
            var command = new GetIdCommand() { Id = id };
            await _mediator.SendAsync(command);
            return Ok();
        }
        [HttpGet("personal/{email}")]
        public async Task<ActionResult> GetPersonal(string email)
        {
            var command = new GetPersonalCommand() { Email = email };
            await _mediator.SendAsync(command);
            return Ok();
        }
        [HttpGet("group/{email}")]
        public async Task<ActionResult<RaApplicationDTO>> GetGroup(string email)
        {
            var command = new GetGroupCommand() { Email = email };
            await _mediator.SendAsync(command);
            return Ok();
        }





    }
}

