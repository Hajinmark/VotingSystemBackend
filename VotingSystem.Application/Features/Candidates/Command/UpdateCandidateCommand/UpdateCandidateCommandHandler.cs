using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VotingSystem.Application.Contracts.Persistence;
using VotingSystem.Application.Contracts.Repositories;
using VotingSystem.Application.DTO;
using VotingSystem.Application.Utilities;

namespace VotingSystem.Application.Features.Candidates.Command.UpdateCandidateCommand
{
    public class UpdateCandidateCommandHandler : IRequestHandler<UpdateCandidateCommand, ResponseEntity>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IRepository<VotingSystem.Domain.Entities.Candidates> repository;
        private readonly ICandidateRepository candidateRepository;
        private readonly IWebHostEnvironment env;
        public UpdateCandidateCommandHandler(IUnitOfWork unitOfWork, IRepository<VotingSystem.Domain.Entities.Candidates> repository,
            IWebHostEnvironment env, ICandidateRepository candidateRepository)
        {
            this.unitOfWork = unitOfWork;
            this.repository = repository;   
            this.env = env;
            this.candidateRepository = candidateRepository;
        }
        public async Task<ResponseEntity> Handle(UpdateCandidateCommand request)
        {
            try
            {
                //var candidate = await this.repository.GetById(request.CandidateID);
                var candidate = await this.candidateRepository.GetCandidatesByID(request.CandidateID);

                if (candidate == null)
                    return null;

                if(candidate != null)
                {
                   
                    candidate.FirstName = request.FirstName;
                    candidate.LastName = request.LastName;
                    candidate.Email = request.Email;
                    candidate.Phone = request.Phone;

                    candidate.CandidateDetails.ElectionID = request.ElectionID;
                    candidate.CandidateDetails.PositionID = request.PositionID;
                    candidate.CandidateDetails.Platform = request.Platform;
                    candidate.CandidateDetails.Status = request.Status;
                    if (request.Photo != null && request.Photo.Length > 0)
                        candidate.ImageFilePath = await SaveImageFilePath(request.Photo);


                    await repository.Update(candidate);
                    await unitOfWork.Commit();

                   
                }

                return new ResponseEntity()
                {
                    Success = true,
                    Message = "Updated Successfully"
                };
            }
            catch
            {
                await unitOfWork.Rollback();
                return new ResponseEntity()
                {
                    Success = false,
                    Message = "Failed to update"
                };
            }
        }

        private async Task<string> SaveImageFilePath(IFormFile filePathImage)
        {
            var uploadFolder = Path.Combine(
                env.WebRootPath,
                "uploads",
                "candidates"
            );

            Directory.CreateDirectory(uploadFolder); // no need for the Exists check

            var ext = Path.GetExtension(filePathImage.FileName).ToLowerInvariant();
            var fileName = $"{Guid.NewGuid():N}{ext}";
            var fullPath = Path.Combine(uploadFolder, fileName);

            await using var stream = new FileStream(fullPath, FileMode.Create);
            await filePathImage.CopyToAsync(stream);

            // Web path, not the disk path
            return $"uploads/candidates/{fileName}";
        }
    }
}
