using MediatR;
using Microsoft.AspNetCore.Mvc;
using ScoreClientApi.Infraestructure.Commands;

namespace ScoreClientApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientController : Controller
    {
        private readonly IMediator _mediator;

        public ClientController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Validate(ValidationClientCommand command)
        {
            var task = await _mediator.Send(command);
            if (task != null) { return NotFound(); }
            return NoContent();
        }
    }
}
