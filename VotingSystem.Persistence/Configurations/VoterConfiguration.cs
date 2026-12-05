using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using VotingSystem.Domain.Entities;

namespace VotingSystem.Persistence.Configurations
{
    public class VoterConfiguration : IEntityTypeConfiguration<Voters>
    {
        public void Configure(EntityTypeBuilder<Voters> builder)
        {
            builder.HasKey(x => x.ID);

            builder.Property(x => x.ID)
                .UseIdentityColumn();

            builder.HasOne(c => c.Users)
                .WithOne(p => p.Voters)
                .HasForeignKey<Voters>(x => x.UserID)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(c => c.ElectionVoter)
                   .WithOne(p => p.Voters)
                   .HasForeignKey(x => x.VoterID)
                   .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
