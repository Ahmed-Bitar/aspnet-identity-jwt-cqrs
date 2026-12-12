using Microsoft.AspNetCore.Mvc;
using MediatR;
using ProjectLib.CQRS.Commands;
using ProjectLib.CQRS.Queries;
using ProjectLib.Data.Model;

namespace ProjectLib.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ClientController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // GET: api/Client
        [HttpGet]
        public async Task<IActionResult> GetAllClients()
        {
            var clients = await _mediator.Send(new GetAllClientsQuery());
            return Ok(clients);
        }

        // GET: api/Client/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetClientById(int id)
        {
            var client = await _mediator.Send(new GetClientByIdQuery(id));
            if (client == null) return NotFound();
            return Ok(client);
        }

        // POST: api/Client
        [HttpPost]
        public async Task<IActionResult> CreateClient([FromBody] Client client)
        {
            var created = await _mediator.Send(new InsertClientCommand(client));
            return Ok(created);
        }

        // PUT: api/Client
        [HttpPut]
        public async Task<IActionResult> UpdateClient([FromBody] Client client)
        {
            var result = await _mediator.Send(new UpdateClientCommand(client));
            if (!result) return NotFound();
            return Ok(new { success = true });
        }

        // DELETE: api/Client/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteClient(int id)
        {
            var result = await _mediator.Send(new DeleteClientCommand(id));
            if (!result) return NotFound();
            return Ok(new { success = true });
        }
    }
}
