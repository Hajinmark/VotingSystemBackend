using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VotingSystem.Application.DTO.Voters;
using VotingSystem.Application.Utilities;

namespace VotingSystem.Application.Features.Voters.Query
{
    public class GetVotersUserQuery : IRequest<List<VoterUsersDTO>>
    {
        public Boolean IsDisplayAll { get; set; }
        public int ? ElectionID { get; set; }
    }
}
