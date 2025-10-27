using Microsoft.AspNetCore.Mvc;
using MyMediator.Interfaces;
using MyMediator.Types;
using Pizdec.CQRS.DTO;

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
        //[HttpPost("personal")]
        //public async Task<ActionResult> PostPersonal(ApplicationDTO application)
        //{
        //    var command = new PostPersonalCommand() { Application = application };
        //    await mediator.SendAsync(command);
        //    return Ok();
        //}
        //[HttpPost("group")]
        //public async Task<ActionResult> PostGroup(ApplicationDTO application)
        //{
        //    var command = new PostGroupCommand() { Application = application };
        //    await mediator.SendAsync(command);
        //    return Ok();
        //}
    }
}
