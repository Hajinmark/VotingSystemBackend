using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using VotingSystem.Application.Contracts.Repositories;
using VotingSystem.Application.DTO.Candidates;
using VotingSystem.Application.Features.Candidates.Query.GetAllCandidates;
using VotingSystem.Domain.Entities;

namespace VotingSystem.Persistence.Repositories
{
    public class CandidateRepository : ICandidateRepository
    {
        private readonly VotingSystemDbContext context;
        public CandidateRepository(VotingSystemDbContext context)
        {
            this.context = context; 
        }

        public async Task<Candidates> CandidateRelatedData(int candidateID)
        {
            var candidate = await context.Candidates
                .Include(x => x.CandidateDetails)
                .FirstOrDefaultAsync(x => x.ID == candidateID);

            if (candidate == null)
                return null;

            return candidate;
        }

        public async Task<List<CandidatesListDTO>> FetchAllCandidates(GetAllCandidatesQuery data)
        {
            var query = from c in context.Candidates
                        join cd in context.CandidateDetails
                        on c.ID equals cd.CandidateID
                        join e in context.Elections
                        on cd.ElectionID equals e.Id
                        join p in context.Positions
                        on cd.PositionID equals p.Id
                        where cd.Status == "Active"
                        select new CandidatesListDTO()
                        {
                            ID = c.ID,
                            CandidateNo = c.CandidateNo,
                            FirstName = c.FirstName,
                            LastName = c.LastName,
                            Email = c.Email,
                            Phone = c.Phone,
                            Photo = c.ImageFilePath,
                            ElectionID = cd.ElectionID,
                            Election = e.Title,
                            PositionID = cd.PositionID,
                            Position = p.Name,
                            Platform = cd.Platform,
                            Status = cd.Status
                        };

            if (!string.IsNullOrEmpty(data.CandidateName))
                query = query.Where(x => (x.FirstName + " " + x.LastName).Contains(data.CandidateName));

            if (data.Election.HasValue)
                query = query.Where(x => x.ElectionID == data.Election);

            if (data.Position.HasValue)
                query = query.Where(x => x.PositionID == data.Position);

            if (!string.IsNullOrEmpty(data.Status))
                query = query.Where(x => x.Status == data.Status);

            return await query.ToListAsync();
        }

        public async Task<Candidates> GetCandidatesByID(int CandidateID)
        {
           var candidate = await context.Candidates
                .Include(x => x.CandidateDetails)
                .FirstOrDefaultAsync(x => x.ID == CandidateID);

            if (candidate == null)
                return null;

            return candidate;

            //if (candidate == null)
            //    return null;

            //return new CandidatesDTO()
            //{
            //    FirstName = candidate.FirstName,
            //    LastName = candidate.LastName,
            //    Email = candidate.Email,
            //    Phone = candidate.Phone,
            //    ImageFilePath = candidate.ImageFilePath,
            //    CandidateDetailsDTO = new CandidateDetailsDTO()
            //    {
            //        ElectionID = candidate.CandidateDetails.ElectionID,
            //        CandidateID = candidate.CandidateDetails.CandidateID,
            //        PositionID = candidate.CandidateDetails.PositionID, 
            //        Status = candidate.CandidateDetails.Status
            //    }

            //};
        }

        public async Task<string> GetLastCandidateNo()
        {
            string candidateNo = "";
            bool isTableEmpty = await context.Candidates.AnyAsync();

            if(!isTableEmpty)
                return candidateNo = "CDT-001";

            var candidate = await context.Candidates
                .OrderByDescending(x => x.ID)
                .FirstAsync();

            int index = candidate.CandidateNo.IndexOf("-");

            candidateNo = candidate.CandidateNo.
                Substring(index + 1);

            return candidateNo;
        }   
    }
}
