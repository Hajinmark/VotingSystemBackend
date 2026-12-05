using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VotingSystem.Application.DTO;
using VotingSystem.Application.DTO.Candidates;
using VotingSystem.Application.DTO.Elections;
using VotingSystem.Application.DTO.Positions;
using VotingSystem.Application.DTO.Voters;
using VotingSystem.Application.Features.Candidates.Command.CreateCandidateCommand;
using VotingSystem.Application.Features.Candidates.Command.DeleteCandidateCommand;
using VotingSystem.Application.Features.Candidates.Command.UpdateCandidateCommand;
using VotingSystem.Application.Features.Candidates.Query.GetAllCandidates;
using VotingSystem.Application.Features.Elections.Command.CreateElection;
using VotingSystem.Application.Features.Elections.Command.DeleteElection;
using VotingSystem.Application.Features.Elections.Command.UpdateElection;
using VotingSystem.Application.Features.Elections.Query.ElectionStatus;
using VotingSystem.Application.Features.Elections.Query.FilterElection;
using VotingSystem.Application.Features.Elections.Query.GetElections;
using VotingSystem.Application.Features.Positions.Command.CreatePosition;
using VotingSystem.Application.Features.Positions.Command.DeletePosition;
using VotingSystem.Application.Features.Positions.Command.NewFolder;
using VotingSystem.Application.Features.Positions.Command.UpdatePosition;
using VotingSystem.Application.Features.Positions.Query.GetPositions;
using VotingSystem.Application.Features.Roles.Command.CreateRoles;
using VotingSystem.Application.Features.Users.Command.CreateUser;
using VotingSystem.Application.Features.Users.Command.LoginUser;
using VotingSystem.Application.Features.Voters.Command;
using VotingSystem.Application.Features.Voters.Query;
using VotingSystem.Application.Utilities;

namespace VotingSystem.Application
{
    public static class RegisterApplicationServices
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddTransient<IMediator, SimpleMediator>();
            services.AddScoped<IRequestHandler<CreateUserCommand, string>, CreateUserCommandHandler>();
            services.AddScoped<IRequestHandler<LoginUserCommand, LoginResponseDTO>, LoginUserCommandHandler>();
            services.AddScoped<IRequestHandler<CreateRolesCommand, string>, CreateRolesCommandHandler>();
            services.AddScoped<IRequestHandler<CreateElectionCommand, CreateElectionsRequest>, CreateElectionCommandHandler>();
            services.AddScoped<IRequestHandler<CreatePositionCommand, CreatePositionRequest>, CreatePositionCommandHandler>();
            services.AddScoped<IRequestHandler<GetElectionStatusQuery, GetElectionStatusResponse[]>, GetElectionStatusQueryHandler>();
            services.AddScoped<IRequestHandler<GetElectionsQuery, List<GetElectionResponse>>, GetElectionQueryHandler>();
            services.AddScoped<IRequestHandler<UpdateElectionCommand, UpdateElectionRequest>, UpdateElectionCommandHandler>();
            services.AddScoped<IRequestHandler<FilterElectionQuery, List<GetElectionResponse>>, FilterElectionQueryHandler>();
            services.AddScoped<IRequestHandler<DeleteElectionCommand, string>, DeleteElectionCommandHandler>();
            services.AddScoped<IRequestHandler<GetPositionsQuery, List<GetPositionsDTO>>,GetPositionsQueryHandler>();
            services.AddScoped<IRequestHandler<DeletePositionCommand, string>, DeletePositionCommandHandler>();
            services.AddScoped<IRequestHandler<UpdatePositionCommand, string>, UpdatePositionCommandHandler>();
            services.AddScoped<IRequestHandler<CreateCandidateCommand, ResponseEntity>, CreateCandidateCommandHandler>();
            services.AddScoped<IRequestHandler<GetAllCandidatesQuery, List<CandidatesListDTO>>, GetAllCandidatesQueryHandler>();
            services.AddScoped<IRequestHandler<GetVotersUserQuery, List<VoterUsersDTO>>, GetVotersUserQueryHandler>();
            services.AddScoped<IRequestHandler<AssignVotersCommand, ResponseEntity>, CreateAssignVotersHandler>();
            services.AddScoped<IRequestHandler<DeleteCandidateCommand, ResponseEntity>, DeleteCandidateCommandHandler>();
            services.AddScoped<IRequestHandler<UpdateCandidateCommand, ResponseEntity>,UpdateCandidateCommandHandler>();

            return services;   
        }
    }
}
