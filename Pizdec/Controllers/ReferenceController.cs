using Microsoft.AspNetCore.Mvc;
using MyMediator.Types;
using Pizdec.CQRS.DTO;
using Pizdec.CQRS.Command;

namespace Pizdec.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ReferenceController : ControllerBase
    {
        private readonly Mediator mediator;
        public ReferenceController(MyMediator.Types.Mediator mediator)
        {
            this.mediator = mediator;
        }

        [HttpGet("departaments")]
        public async Task<ActionResult<DepartamentDTO>> GetDepartaments()
        {
            var command = new GetDepartmentsCommand() { };
            await mediator.SendAsync(command);
            return Ok();
        }
        [HttpGet("departaments/{id}/emploees")]
        public async Task<ActionResult<DepartamentDTO>> GetEmployeesByIdDepartment(int id)
        {
            var command = new GetEmployeesByIdDepartmentCommand() { Id = id };
            await mediator.SendAsync(command);
            return Ok();
        }
    }
}
