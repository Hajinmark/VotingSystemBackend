using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VotingSystem.Domain.Entities
{
    public class Voters
    {
        [Key]
        public int ID { get; set; }
        //Foreign Key
        public int UserID { get; set; }
        public string VoterNo { get; set; } = null!;
        public string Status { get; set; } = null!;
        public byte HasDeleted { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public Users Users { get; set; } = null!;
        public ICollection<ElectionVoters> ElectionVoter { get; set; } = new List<ElectionVoters>();
    }
}
