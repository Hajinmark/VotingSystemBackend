using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VotingSystem.Application.DTO.Candidates;
using VotingSystem.Application.Features.Candidates.Query.GetAllCandidates;
using VotingSystem.Domain.Entities;

namespace VotingSystem.Application.Contracts.Repositories
{
    public interface ICandidateRepository 
    {
        Task<string> GetLastCandidateNo();
        Task<List<CandidatesListDTO>> FetchAllCandidates(GetAllCandidatesQuery data);
        Task<Candidates> CandidateRelatedData(int candidateI);
        Task<Candidates> GetCandidatesByID(int CandidateID);
    }
}
