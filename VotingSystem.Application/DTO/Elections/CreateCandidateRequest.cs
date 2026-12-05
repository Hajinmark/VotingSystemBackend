using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VotingSystem.Application.DTO.Elections
{
    public class CreateCandidateRequest
    {
        public string CandidateNo { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public byte[]? Photo { get; set; }
        public string? PhotoContent { get; set; }
        public string Email { get; set; } = null!;
        public string? Phone { get; set; }

        public int ElectionID { get; set; }
        //public int CandidateID { get; set; }
        public int PositionID { get; set; }
        public string? Platform { get; set; }
        public string Status { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
