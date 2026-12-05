using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VotingSystem.API.DTO;
using VotingSystem.API.DTO.Candidate;
using VotingSystem.Application.Features.Candidates.Command.CreateCandidateCommand;
using VotingSystem.Application.Features.Candidates.Command.DeleteCandidateCommand;
using VotingSystem.Application.Features.Candidates.Command.UpdateCandidateCommand;
using VotingSystem.Application.Features.Candidates.Query.GetAllCandidates;
using VotingSystem.Application.Features.Elections.Query.ElectionStatus;
using VotingSystem.Application.Utilities;

namespace VotingSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CandidateController : ControllerBase
    {
        private readonly IMediator mediator;
        public CandidateController(IMediator mediator)
        {
            this.mediator = mediator;
        }

        [HttpPost("CreateCandidates")]
        public async Task<ActionResult<ResponseEntity>> CreateCandidates([FromForm] CandidateRequest request)
        {
            var command = new CreateCandidateCommand()
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Photo = request.Photo,
                Email = request.Email,
                Phone = request.Phone,
                ElectionID = request.ElectionID,
                PositionID = request.PositionID,
                Platform = request.Platform,
                Status = request.Status
            };

            var result = await mediator.Send(command);
            return Ok(result);
        }

        [HttpGet("GetAllCandidates")]
        public async Task<ActionResult<List<AllCandidateListDTO>>> GetAllCandidates(string? candidateName, int? election, int? position, string? status)
        {
            var command = new GetAllCandidatesQuery()
            {
                CandidateName = candidateName,
                Election = election,
                Position = position,
                Status = status
            };

            var result = await mediator.Send(command);
            return Ok(result);

        }

        [HttpPut("DeleteCandidate")]
        public async Task<ActionResult<ResponseEntity>> DeleteCandidate([FromQuery] int CandidateID)
        {
            var command = new DeleteCandidateCommand()
            {
                CandidateID = CandidateID   
            };

            var result = await mediator.Send(command);
            return Ok(result);  
        }

        [HttpPut("UpdateCandidate")]
        public async Task<ActionResult<ResponseEntity>> UpdateCandidate([FromForm] UpdateCandidateDTO request)
        {
            var command = new UpdateCandidateCommand()
            {
                CandidateID = request.CandidateID,
                FirstName = request.FirstName,
                LastName = request.LastName,
                Photo = request.Photo,
                Email = request.Email,
                Phone = request.Phone,
                ElectionID = request.ElectionID,
                PositionID = request.PositionID,
                Platform = request.Platform,
                Status = request.Status
            };

            var result = await mediator.Send(command);
            return Ok(result);
        }

    }
}
