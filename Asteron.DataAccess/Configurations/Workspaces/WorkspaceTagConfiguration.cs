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
    public class WorkspaceTagConfiguration : IEntityTypeConfiguration<WorkspaceTag>
    {
        public void Configure(EntityTypeBuilder<WorkspaceTag> builder)
        {
            builder.HasKey(x  => x.Id);

            builder.Property(x => x.Name)
                   .HasMaxLength(256);

            builder.Property(x => x.CreatedAt);

            builder.HasOne<Users>()
                   .WithMany()
                   .HasForeignKey(x => x.CreatedBy)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne<Workspace>()
                   .WithMany()
                   .HasForeignKey(x => x.workspaceId)
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
