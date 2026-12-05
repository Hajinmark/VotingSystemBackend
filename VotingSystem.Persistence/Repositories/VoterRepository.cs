using Azure.Core;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using VotingSystem.API.DTO;
using VotingSystem.Application.Contracts.Repositories;
using VotingSystem.Application.DTO;
using VotingSystem.Application.DTO.Voters;
using VotingSystem.Application.Features.Voters.Command;
using VotingSystem.Application.Features.Voters.Query;
using VotingSystem.Domain.Entities;

namespace VotingSystem.Persistence.Repositories
{
    public class VoterRepository : IVoterRepository
    {
        private readonly VotingSystemDbContext context;
        private readonly PaginationRequest pagination;
        public VoterRepository(VotingSystemDbContext context)
        {
            this.context = context;
            this.pagination = new PaginationRequest();  
        }

        public async Task AssignVoterElection(List<ElectionVoters> request)
        {
            await context.ElectionVoters.AddRangeAsync(request);    
        }

        public async Task<List<VoterUsersDTO>> FetchUserVoters(GetVotersUserQuery request)
        {
            
            if(request.IsDisplayAll.Equals(true) && request.ElectionID.HasValue)
            {
                var query = from u in context.Users
                            join ud in context.UserDetails
                                on u.Id equals ud.UserId
                            join v in context.Voters
                                on u.Id equals v.UserID
                            join ev in context.ElectionVoters
                                on v.ID equals ev.VoterID into VotersTable
                            where v.Status == "Active"
                            && v.HasDeleted == 0
                            && (from r in context.Roles
                                where r.RoleName.Contains("voter")
                                select r.RoleId).Contains(u.RoleId)
                            from ev in VotersTable.DefaultIfEmpty()
                            select new VoterUsersDTO()
                            {
                                UserID = u.Id,
                                Username = u.Username,
                                VoterID = v.ID,
                                FirstName = ud.FirstName,
                                LastName = ud.LastName,
                                Email = ud.Email,
                                ElectionID = ev.ElectionID,
                                Election = (
                                        from e in context.Elections
                                        where e.Id == ev.ElectionID
                                        select e.Title
                                    ).FirstOrDefault() ?? "",
                                HasVoted = ev.HasVoted != null ? ev.HasVoted : null,
                                RegisteredAt = ev.RegisteredAt != null ? ev.RegisteredAt.Value : null,
                            };

                return await query.Where(x => x.ElectionID == null || x.ElectionID != request.ElectionID)

                .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                .Take(pagination.PageSize)
                .ToListAsync();
            }

            else
            {
                var query = from u in context.Users
                            join ud in context.UserDetails
                                on u.Id equals ud.UserId
                            join v in context.Voters
                                on u.Id equals v.UserID
                            join ev in context.ElectionVoters
                                on v.ID equals ev.VoterID
                            join e in context.Elections
                                on ev.ElectionID equals e.Id
                            where v.Status == "Active" && v.HasDeleted == 0
                            select new VoterUsersDTO()
                            {
                                UserID = u.Id,
                                Username = u.Username,
                                VoterID = v.ID,
                                FirstName = ud.FirstName,
                                LastName = ud.LastName,
                                Email = ud.Email,
                                ElectionID = ev.ElectionID,
                                Election = e.Title,
                                HasVoted = ev.HasVoted != null ? ev.HasVoted : null,
                                RegisteredAt = ev.RegisteredAt != null ? ev.RegisteredAt.Value : null,
                            };

                return await query
               .Skip((pagination.PageNumber - 1) * pagination.PageSize)
               .Take(pagination.PageSize)
               .ToListAsync();
            }
        }
    }
}
