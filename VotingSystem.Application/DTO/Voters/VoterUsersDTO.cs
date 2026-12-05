using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VotingSystem.Application.DTO.Voters
{
    public class VoterUsersDTO
    {
        public int UserID { get; set; }
        public int VoterID { get; set; }
        public string Username { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public int ? ElectionID { get; set; }
        public string Election { get; set; } = null!;
        public byte ? HasVoted { get; set; }
        public DateTime ? RegisteredAt { get; set; }
    }
}
