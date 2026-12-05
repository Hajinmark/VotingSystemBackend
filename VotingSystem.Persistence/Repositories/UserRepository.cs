using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VotingSystem.Application.Contracts.Repositories;
using VotingSystem.Application.Exceptions;
using VotingSystem.Application.Features.Users.Command.LoginUser;
using VotingSystem.Domain.Entities;

namespace VotingSystem.Persistence.Repositories
{
    public class UserRepository : Repository<Users>, IUserRepository
    {
        private readonly VotingSystemDbContext context;

        public UserRepository(VotingSystemDbContext context) : base(context) 
        {
            this.context = context;
        }

        public async Task<string> GenerateVoterNo()
        {
            var hasData = await this.context.Users.AnyAsync();
            var lastData = await this.context.Voters
                .OrderByDescending(x => x.ID)
                .FirstOrDefaultAsync();
            string voterNo = "";

            if (!hasData)
                return voterNo = "VTR-001";

            if (lastData != null)
            {
                string nextCount = lastData.VoterNo.Substring(4) ?? string.Empty;

                int number = int.Parse(nextCount) + 1;

                voterNo = "VTR-" + number.ToString("D3");
            }

            return voterNo;

        }

        public async Task<int> GetRole(string role)
        {
            var roles = await context.Roles
                .FirstOrDefaultAsync(x => x.RoleName.Contains(role));

            if (roles == null)
                return 0;

            return roles.RoleId;
        }

        public async Task<UsersDTO> GetByUsername(string username)
        {
            
            var user = await context.Users
                .Include(x => x.Roles)
                .Include(x => x.UserDetails)
                .FirstOrDefaultAsync(x => x.Username == username);

            try
            {
                if (user == null)
                    return null;

                var dto = new UsersDTO()
                {
                    Id = user.Id,
                    Username = user.Username,
                    PasswordHash = user.PasswordHash,
                    RoleId = user.RoleId,
                    UserDetails = new UserDetailsDTO
                    {
                        FirstName = user.UserDetails?.FirstName ?? "",
                        LastName = user.UserDetails?.LastName ?? "",
                        Email = user.UserDetails?.Email ?? "",
                    },
                    Roles = new RolesDTO
                    {
                        RoleName = user.Roles?.RoleName ?? ""
                    }
                };

                return dto;
            }
            catch
            {
                throw;
            }
           
        }

        public async Task<string> IsEmailOrUsernameExist(string? username, string ? email)
        {
            try
            {
                //var isEmailExist = await context.UserDetails
                //    .AnyAsync(x => x.Email == email);

                var isUsernameExist = await context.Users
                    .AnyAsync(x => x.Username == username);

                //if (isEmailExist == true)
                //    return "Email Exist";

                if (isUsernameExist == true)
                    return "Username Exist";

                return "Not exist";

            }
            catch
            {
                throw;
            }
            
        }
    }
}
