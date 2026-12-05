using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VotingSystem.Application.Contracts.Persistence;
using VotingSystem.Application.Contracts.Repositories;
using VotingSystem.Application.Features.Positions.Command.NewFolder;
using VotingSystem.Application.Utilities;

namespace VotingSystem.Application.Features.Positions.Command.UpdatePosition
{
    public class UpdatePositionCommandHandler : IRequestHandler<UpdatePositionCommand, string>
    {
        private readonly IPositionRepository repository;
        private readonly IUnitOfWork unitOfWork;
        public UpdatePositionCommandHandler(IPositionRepository repository, IUnitOfWork unitOfWork)
        {
            this.repository = repository;
            this.unitOfWork = unitOfWork;
        }
        public async Task<string> Handle(UpdatePositionCommand request)
        {
            try
            {
                var position = await repository.UpdatePosition(request);

                if (!position.Contains("update"))
                    return "Failed to update";

                await unitOfWork.Commit();
                return "Successfully Updated";
            }
            catch
            {
                await unitOfWork.Rollback();    
                throw;
            }
        }
    }
}
