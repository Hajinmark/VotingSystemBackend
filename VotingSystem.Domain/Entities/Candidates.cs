using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VotingSystem.Domain.Entities
{
    public class Candidates
    {
        [Key]
        public int ID { get; set; }
        public string CandidateNo { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        //public byte[]? Photo { get; set; }
        //public string? PhotoContent { get; set; }
        public string ? ImageFilePath  { get; set; }
        public string Email { get; set; } = null!;
        public string ? Phone { get; set; }

        // Ref Navigation
        public CandidateDetails CandidateDetails { get; set; } = null!;

    }
}
