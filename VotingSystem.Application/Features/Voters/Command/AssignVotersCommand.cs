using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VotingSystem.Application.DTO;
using VotingSystem.Application.Utilities;

namespace VotingSystem.Application.Features.Voters.Command
{
    public class AssignVotersCommand : IRequest<ResponseEntity>
    {
        public List<CreateAssignVotersCommand> Voters { get; set; } = null!;
    }
}
