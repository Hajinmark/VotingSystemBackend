using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VotingSystem.Application.DTO.Candidates;
using VotingSystem.Application.Utilities;

namespace VotingSystem.Application.Features.Candidates.Query.GetAllCandidates
{
    public class GetAllCandidatesQuery : IRequest<List<CandidatesListDTO>>
    {
        public string ? CandidateName { get; set; }
        public int ? Election { get; set; }
        public int ? Position { get; set; }
        public string ? Status { get; set; }
    }
}
