using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Asteron.DataAccess.Entities;
namespace Asteron.DataAccess.Configurations.Workspaces
{
    public class WorkspaceConfiguration : IEntityTypeConfiguration<Workspace>
    {
        public void Configure(EntityTypeBuilder<Workspace> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                   .IsRequired()
                   .HasMaxLength(256);

            builder.Property(x =>x.Description)
                   .HasMaxLength(256);

            builder.Property(x => x.CreatedAt)
                   .IsRequired();

            builder.Property(x => x.ArchivedAt);

            builder.HasOne<Users>()
                   .WithMany()
                   .HasForeignKey(x => x.CreatedBy)
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
