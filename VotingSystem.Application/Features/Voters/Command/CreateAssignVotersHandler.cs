using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VotingSystem.Application.Contracts.Persistence;
using VotingSystem.Application.Contracts.Repositories;
using VotingSystem.Application.DTO;
using VotingSystem.Application.Utilities;
using VotingSystem.Domain.Entities;

namespace VotingSystem.Application.Features.Voters.Command
{
    public class CreateAssignVotersHandler : IRequestHandler<AssignVotersCommand, ResponseEntity>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IVoterRepository repository;

        public CreateAssignVotersHandler(IUnitOfWork unitOfWork, IVoterRepository repository)
        {
            this.unitOfWork = unitOfWork; 
            this.repository = repository;   
        }

        public async Task<ResponseEntity> Handle(AssignVotersCommand request)
        {
            try
            {
                if (request != null)
                {
                    var voters = request.Voters
                        .Select(x => new ElectionVoters
                        {
                            VoterID = x.VoterID,
                            ElectionID = x.ElectionID,
                            RegisteredAt = DateTime.Now
                        }).ToList();

                    await this.repository.AssignVoterElection(voters);
                    await this.unitOfWork.Commit();

                }

                return new ResponseEntity()
                {
                    Message = "Inserted Successfully",
                    Success = true
                };
            }

            catch
            {
                await this.unitOfWork.Rollback();
                throw;
            }
        }
    }
}
