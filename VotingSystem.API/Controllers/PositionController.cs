using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using VotingSystem.API.DTO.Positions;
using VotingSystem.Application.DTO.Positions;
using VotingSystem.Application.Features.Elections.Query.GetElections;
using VotingSystem.Application.Features.Positions.Command;
using VotingSystem.Application.Features.Positions.Command.CreatePosition;
using VotingSystem.Application.Features.Positions.Command.DeletePosition;
using VotingSystem.Application.Features.Positions.Command.NewFolder;
using VotingSystem.Application.Features.Positions.Query.GetPositions;
using VotingSystem.Application.Utilities;

namespace VotingSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PositionController : ControllerBase
    {
        private readonly IMediator mediator;
        public PositionController(IMediator mediator)
        {
            this.mediator = mediator;   
        }

        [HttpPost("CreatePosition")]
        public async Task<ActionResult<CreatePositionDTO>> CreatePosition(CreatePositionDTO request)
        {
            try
            {
                var command = new CreatePositionCommand()
                {
                    ElectionId = request.ElectionId,
                    PositionName = request.PositionName,
                    Description = request.Description,
                    DisplayOrder = request.DisplayOrder
                };

                var result = await mediator.Send(command);
                return Ok(result);
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
                throw;
            }
           
        }

        [HttpGet("RetrievePositions")]
        public async Task<ActionResult<List<GetPositionResponse>>> RetrievePositions(string ? ElectionName, string ? PositionName, int ? ElectionID)
        {
            var command = new GetPositionsQuery()
            {
                ElectionName = ElectionName, 
                PositionName = PositionName,
                ElectionID = ElectionID
            };
            var result = await mediator.Send(command);
            return Ok(result);
        }

        [HttpDelete("DeletePosition")]
        public async Task<ActionResult<string>> DeletePosition(int positionId)
        {
            var command = new DeletePositionCommand()
            {
                PositionID = positionId
            };

            var result = await mediator.Send(command);
            return Ok(result);

        }


        [HttpPut("UpdatePosition")]
        public async Task<ActionResult<string>> UpdatePosition(UpdatePositionDTO request)
        {
            var command = new UpdatePositionCommand()
            {
                PositionID = request.PositionID,
                PositionName = request.PositionName,
                Description = request.Description,
                DisplayOrder = request.DisplayOrder
            };

            var result = await mediator.Send(command);
            return Ok(result);

        }
    }
}
