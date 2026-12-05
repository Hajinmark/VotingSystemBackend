using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VotingSystem.API.DTO.Voters;
using VotingSystem.Application.DTO.Voters;
using VotingSystem.Application.Features.Voters.Command;
using VotingSystem.Application.Features.Voters.Query;
using VotingSystem.Application.Utilities;

namespace VotingSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VoterController : ControllerBase
    {
        private readonly IMediator mediator;

        public VoterController(IMediator mediator)
        {
           this.mediator = mediator;         
        }

        [HttpGet("FetchUserVoters")]
        public async Task<ActionResult<List<VoterUsersResponse>>> FetchUserVoters([FromQuery]GetVotersUserQuery request)
        {
            var command = new GetVotersUserQuery()
            {
                IsDisplayAll = request.IsDisplayAll,
                ElectionID = request.ElectionID
            };

            var result = await mediator.Send(command);  
            return Ok(result);
        }

        [HttpPost("AssignVoterElection")]
        public async Task<ActionResult> AssignVoterElection(AssignVotersCommand request)
        {
            var result = await this.mediator.Send(request);
            return Ok(result);  
        }
    }
}
