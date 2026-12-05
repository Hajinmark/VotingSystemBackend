using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VotingSystem.Application.DTO;
using VotingSystem.Application.DTO.Voters;
using VotingSystem.Application.Features.Voters.Command;
using VotingSystem.Application.Features.Voters.Query;
using VotingSystem.Domain.Entities;

namespace VotingSystem.Application.Contracts.Repositories
{
    public interface IVoterRepository
    {
        Task<List<VoterUsersDTO>> FetchUserVoters(GetVotersUserQuery request);
        Task AssignVoterElection(List<ElectionVoters> request);
    }
}
