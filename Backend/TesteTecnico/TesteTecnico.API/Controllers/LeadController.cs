using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mime;
using TesteTecnico.Application.Commands;
using TesteTecnico.Application.DTOs;
using TesteTecnico.Application.Queries;

namespace TesteTecnico.API.Controllers
{
    [ApiController]
    [Route("leadApi/[controller]")]
    [Produces(MediaTypeNames.Application.Json)]
    public class LeadController : ControllerBase
    {
        private readonly IMediator _mediator;

        public LeadController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("pending")]
        [ProducesResponseType(typeof(IEnumerable<LeadInvitedDTO>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetInvited()
        {
            var leads = await _mediator.Send(new GetInvitedLeadQuery());
            return Ok(leads);
        }


        [HttpGet("accepted")]
        [ProducesResponseType(typeof(IEnumerable<LeadAcceptedDTO>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAccepted() 
        {
            var leads = await _mediator.Send(new GetAcceptedLeadQuery());
            return Ok(leads);
        }


        [HttpPut("{id}/decline")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Decline(long id)
        {
            var commmand = new DeclineLeadCommand(id);
            try
            {
                await _mediator.Send(commmand);
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpPut("{id}/accept")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Accept(long id) 
        {
            var commmand = new AcceptLeadCommand(id);
            try
            {
                await _mediator.Send(commmand);
                return NoContent();
            }
            catch (InvalidOperationException ex) 
            {
                return BadRequest(ex.Message);
            }

            
        }
    }
}
