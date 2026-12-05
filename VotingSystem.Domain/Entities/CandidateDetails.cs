using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VotingSystem.Domain.Entities
{
    public class CandidateDetails
    {
        [Key]
        public int ID { get; set; }
        // FK Reference Elections
        public int ElectionID { get; set; }
        // FK Reference Candidates
        public int CandidateID { get; set; }
        // FK Reference Position
        public int PositionID { get; set; }
        public string ? Platform { get; set; }
        public string Status { get; set; } = null!;

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        // Reference Navigation
        public Candidates Candidates { get; set; } = null!;
        public Election Elections { get; set; } = null!;
        public Position Positions { get; set; } = null!;
    }
}
