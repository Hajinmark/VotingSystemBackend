using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VotingSystem.Application.Contracts.Persistence;
using VotingSystem.Application.Contracts.Repositories;
using VotingSystem.Application.Utilities;

namespace VotingSystem.Application.Features.Positions.Command.DeletePosition
{
    public class DeletePositionCommandHandler : IRequestHandler<DeletePositionCommand, string>
    {
        private readonly IPositionRepository repository;
        private readonly IUnitOfWork unitOfWork;
        public DeletePositionCommandHandler(IPositionRepository repository, IUnitOfWork unitOfWork)
        {
            this.repository = repository;   
            this.unitOfWork = unitOfWork;   
        }
        public async Task<string> Handle(DeletePositionCommand request)
        {
            try
            {
                var position = await repository.DeletePosition(request.PositionID);

                if (position.Contains("not exist"))
                    return "Position ID Not Found";

                await unitOfWork.Commit();
                return "Position ID successfully Deleted";
            }
            catch
            {
                await unitOfWork.Rollback();
                throw;
            }
            
        }
    }
}
