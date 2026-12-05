using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VotingSystem.Application.Contracts.Repositories;
using VotingSystem.Application.DTO.Candidates;
using VotingSystem.Application.Utilities;

namespace VotingSystem.Application.Features.Candidates.Query.GetAllCandidates
{
    public class GetAllCandidatesQueryHandler : IRequestHandler<GetAllCandidatesQuery, List<CandidatesListDTO>>
    {
        private readonly ICandidateRepository candidateRepository;
        public GetAllCandidatesQueryHandler(ICandidateRepository candidateRepository)
        {
            this.candidateRepository = candidateRepository; 
        }
        public async Task<List<CandidatesListDTO>> Handle(GetAllCandidatesQuery request)
        {
            try
            {
                var result = await candidateRepository.FetchAllCandidates(request);
                return result;
            }
            catch
            {
                return null;
            }
        }
    }
}
