using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VotingSystem.Application.Utilities;

namespace VotingSystem.Application.Features.Positions.Command.DeletePosition
{
    public class DeletePositionCommand : IRequest<string>
    {
        public int PositionID { get; set; } 
    }
}
