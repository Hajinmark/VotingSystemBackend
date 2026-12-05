using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VotingSystem.Application.Contracts.Persistence;
using VotingSystem.Application.Contracts.Repositories;
using VotingSystem.Application.DTO;
using VotingSystem.Application.DTO.Elections;
using VotingSystem.Application.Utilities;

namespace VotingSystem.Application.Features.Candidates.Command.CreateCandidateCommand
{
    public class CreateCandidateCommandHandler : IRequestHandler<CreateCandidateCommand, ResponseEntity>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IRepository<VotingSystem.Domain.Entities.Candidates> repository;
        private readonly ICandidateRepository candidateRepository;
        private readonly string _root;
        private readonly IWebHostEnvironment env;
        public CreateCandidateCommandHandler(IUnitOfWork unitOfWork, IRepository<VotingSystem.Domain.Entities.Candidates> repository, 
            ICandidateRepository candidateRepository, IWebHostEnvironment env)
        {
            this.unitOfWork = unitOfWork;
            this.repository = repository;
            this.candidateRepository = candidateRepository;
            //_root = Path.Combine(env.ContentRootPath, "Uploads");
            this.env = env;
        }
        public async Task<ResponseEntity> Handle(CreateCandidateCommand request)
        {
            try
            {   
                var lastCandidateNo = await this.candidateRepository.GetLastCandidateNo();
                int candidateNo;

                if (lastCandidateNo == "CDT-001")
                    candidateNo = 001;

                else
                    candidateNo = int.Parse(lastCandidateNo) + 1;


                var candidate = new VotingSystem.Domain.Entities.Candidates()
                {
                    CandidateNo = "CDT-" + candidateNo.ToString("D3"),
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    Email = request.Email,
                    Phone = request.Phone,
                    ImageFilePath = request.Photo != null && request.Photo.Length > 0 ? 
                        await SaveImageFilePath(request.Photo) : null,

                        CandidateDetails = new Domain.Entities.CandidateDetails()
                        {
                            ElectionID = request.ElectionID,
                            PositionID = request.PositionID,
                            Platform = request.Platform,
                            Status = "Active",
                            CreatedAt = DateTime.Now,
                            UpdatedAt = DateTime.Now
                        }
                };

                await repository.Add(candidate);
                await this.unitOfWork.Commit();

                var result = new ResponseEntity()
                {
                    Success = true,
                    Message = "Success"
                };

                return result;
            }
            catch
            {
                await this.unitOfWork.Rollback();
                throw;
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
