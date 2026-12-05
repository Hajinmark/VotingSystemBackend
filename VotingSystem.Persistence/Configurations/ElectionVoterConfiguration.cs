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
    public class ElectionVoterConfiguration : IEntityTypeConfiguration<ElectionVoters>
    {
        public void Configure(EntityTypeBuilder<ElectionVoters> builder)
        {
            builder.HasKey(x => x.ID);

            builder.Property(x => x.ID)
                .UseIdentityColumn();


            builder.HasOne(c => c.Election)
                .WithMany(p => p.ElectionVoters)
                .HasForeignKey(x => x.ElectionID);
        }
    }
}
