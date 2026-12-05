using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VotingSystem.Domain.Entities;

namespace VotingSystem.Application.DTO.Candidates
{
    public class CandidateDetailsDTO
    {
        public int CandidateDetailsID { get; set; }
        public int ElectionID { get; set; }
        public int CandidateID { get; set; }
        public int PositionID { get; set; }
        public string? Platform { get; set; }
        public string Status { get; set; } = null!;

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public CandidatesDTO CandidatesDTO { get; set; } = null!;
    }
}
