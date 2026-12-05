using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using VotingSystem.Domain.Entities;

namespace VotingSystem.Persistence.Configurations
{
    public class CandidateConfiguration : IEntityTypeConfiguration<Candidates>
    {
        public void Configure(EntityTypeBuilder<Candidates> builder)
        {
            builder.HasKey(x => x.ID);

            builder.Property(x => x.ID)
                .UseIdentityColumn();

            builder.HasOne(c => c.CandidateDetails) // Child
                   .WithOne(p => p.Candidates) // Parent
                   .HasForeignKey<CandidateDetails>(c => c.CandidateID) // Specify which class holds the foreign key
                   .OnDelete(DeleteBehavior.Cascade);

        }
    }
}

