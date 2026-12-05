using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VotingSystem.Application.Contracts.Repositories;
using VotingSystem.Application.DTO.Voters;
using VotingSystem.Application.Utilities;

namespace VotingSystem.Application.Features.Voters.Query
{
    public class GetVotersUserQueryHandler : IRequestHandler<GetVotersUserQuery, List<VoterUsersDTO>>
    {
        private readonly IVoterRepository voterRepository;
        public GetVotersUserQueryHandler(IVoterRepository voterRepository)
        {
            this.voterRepository = voterRepository;
        }
        public async Task<List<VoterUsersDTO>> Handle(GetVotersUserQuery request)
        {
            try
            {
                return await this.voterRepository.FetchUserVoters(request);

            }
            catch
            {
                return null;
            }
        }
    }
}
