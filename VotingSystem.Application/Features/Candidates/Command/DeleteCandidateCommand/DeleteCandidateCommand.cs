using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VotingSystem.Application.DTO;
using VotingSystem.Application.Utilities;

namespace VotingSystem.Application.Features.Candidates.Command.DeleteCandidateCommand
{
    public class DeleteCandidateCommand : IRequest<ResponseEntity>
    {
        public int CandidateID { get; set; }
    }
}
