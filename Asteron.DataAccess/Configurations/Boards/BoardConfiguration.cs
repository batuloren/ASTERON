using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Asteron.DataAccess.Entities;
namespace Asteron.DataAccess.Configurations.Boards
{
    public class BoardConfiguration : IEntityTypeConfiguration<Board>
    {
        public void Configure(EntityTypeBuilder<Board> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                   .HasMaxLength(256);

            builder.Property(x =>x.Description)
                   .HasMaxLength(256);

            builder.Property(x => x.Position);

            builder.Property(x => x.CreatedAt)
                   .IsRequired();

            builder.Property(x => x.ArchivedAt)
                   .IsRequired(false);

            builder.HasOne<Workspace>()
                   .WithMany()
                   .HasForeignKey(x => x.workspaceId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne<Users>()
                   .WithMany()
                   .HasForeignKey(x => x.CreatedBy)
                   .OnDelete(DeleteBehavior.NoAction);
        }

    }
}
