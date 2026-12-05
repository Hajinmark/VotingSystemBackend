using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VotingSystem.Application.DTO.Candidates
{
    public class CandidatesDTO
    {
        public int CandidateID { get; set; }
        public string ? FirstName { get; set; }
        public string ? LastName { get; set; }
        public string ? Email { get; set; }
        public string ? Phone { get; set; }
        public string ? Status { get; set; }
        public string ? ImageFilePath { get; set; }

        //public CandidateDetailsDTO CandidateDetailsDTO { get; set; } = null!;
    }
}
