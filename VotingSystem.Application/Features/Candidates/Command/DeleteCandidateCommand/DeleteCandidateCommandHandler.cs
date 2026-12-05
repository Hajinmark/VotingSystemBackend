using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VotingSystem.Application.Contracts.Persistence;
using VotingSystem.Application.Contracts.Repositories;
using VotingSystem.Application.DTO;
using VotingSystem.Application.Utilities;

namespace VotingSystem.Application.Features.Candidates.Command.DeleteCandidateCommand
{
    public class DeleteCandidateCommandHandler : IRequestHandler<DeleteCandidateCommand, ResponseEntity>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRepository<VotingSystem.Domain.Entities.Candidates> _repository;
        private readonly ICandidateRepository candidateRepository;
        public DeleteCandidateCommandHandler(IUnitOfWork _unitOfWork, IRepository<VotingSystem.Domain.Entities.Candidates> _repository,
            ICandidateRepository candidateRepository)
        {
            this._unitOfWork = _unitOfWork;
            this._repository = _repository;
            this.candidateRepository = candidateRepository; 
        }
        public async Task<ResponseEntity> Handle(DeleteCandidateCommand request)
        {
            var candidate = await this.candidateRepository.CandidateRelatedData(request.CandidateID);
            
            try
            {
                if (candidate == null)
                {
                    return new ResponseEntity()
                    {
                        Message = "The Candidate ID you entered does not exist",
                        Success = false
                    };

                }

                candidate.CandidateDetails.Status = "Inactive";

                await this._repository.Update(candidate);
                await this._unitOfWork.Commit();

                return new ResponseEntity()
                {
                    Message = "Successfully Deleted",
                    Success = true
                };
            }

            catch
            {
               await this._unitOfWork.Rollback();
               throw;
            }
            
        }
    }
}
