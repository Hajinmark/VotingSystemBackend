using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VotingSystem.Application.DTO.Candidates
{
    public class CandidatesListDTO
    {
        public int ID { get; set; }
        public string CandidateNo { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string ? Phone { get; set; }
        public string ? Photo { get; set; }
        public int ElectionID { get; set; }
        public string Election { get; set; } = null!;
        public int PositionID { get; set; }
        public string Position { get; set; } = null!;
        public string? Platform { get; set; }
        public string Status { get; set; } = null!;
    }
}
