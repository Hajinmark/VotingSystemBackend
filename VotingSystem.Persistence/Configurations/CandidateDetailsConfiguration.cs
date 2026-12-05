using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VotingSystem.Domain.Entities;

namespace VotingSystem.Persistence.Configurations
{
    public class CandidateDetailsConfiguration : IEntityTypeConfiguration<CandidateDetails>
    {
        public void Configure(EntityTypeBuilder<CandidateDetails> builder)
        {
            builder.HasKey(x => x.ID);

            builder.Property(x => x.ID)
                   .UseIdentityColumn();

            builder.Property(p => p.Platform)
                   .IsRequired()
                   .HasMaxLength(500);

            builder.HasOne(c => c.Elections) // Child
                   .WithMany(p => p.CandidateDetails) // Parent
                   .HasForeignKey(c => c.ElectionID);

            builder.HasOne(c => c.Positions)
                   .WithMany(p => p.CandidateDetails)
                   .HasForeignKey(c => c.PositionID)
                   .OnDelete(DeleteBehavior.NoAction);

        }
    }
}
