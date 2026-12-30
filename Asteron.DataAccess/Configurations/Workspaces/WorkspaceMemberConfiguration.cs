using Asteron.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteron.DataAccess.Configurations.Workspaces
{
    public class WorkspaceMemberConfiguration : IEntityTypeConfiguration<WorkspaceMember>
    {
        public void Configure(EntityTypeBuilder<WorkspaceMember> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.CreatedAt);

            builder.HasOne<Workspace>()
                   .WithMany()
                   .HasForeignKey(x => x.workspaceId);

            builder.HasOne<Users>()
                   .WithMany()
                   .HasForeignKey(x =>x.userId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne<Users>()
                   .WithMany()
                   .HasForeignKey(x => x.CreatedBy)
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
