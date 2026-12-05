using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VotingSystem.Application.DTO;
using VotingSystem.Application.DTO.Elections;
using VotingSystem.Application.Utilities;

namespace VotingSystem.Application.Features.Candidates.Command.CreateCandidateCommand
{
    public class CreateCandidateCommand : IRequest<ResponseEntity>
    {
        //public string CandidateNo { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public IFormFile ? Photo { get; set; }
        //public string? PhotoContent { get; set; }
        public string Email { get; set; } = null!;
        public string? Phone { get; set; }

        public int ElectionID { get; set; }
        public int PositionID { get; set; }
        public string? Platform { get; set; }
        public string Status { get; set; } = null!;
    }
}
