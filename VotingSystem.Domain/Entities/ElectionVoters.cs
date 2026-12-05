using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VotingSystem.Domain.Entities
{
    public class ElectionVoters
    {
        [Key]
        public int ID { get; set; }
        // Foreign Key
        public int VoterID { get; set; }
        // Foreign Key
        public int ? ElectionID { get; set; }
        public byte ? HasVoted { get; set; }
        public DateTime ? RegisteredAt { get; set; }

        public Voters ? Voters { get; set; }
        public Election ? Election  { get; set; }
    }
}
