using Asteron.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteron.DataAccess.Configurations.Lists
{
    public class ListConfiguration : IEntityTypeConfiguration<List>
    {
        public void Configure(EntityTypeBuilder<List> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                   .HasMaxLength(50);

            builder.Property(x => x.CreatedAt)
                   .IsRequired();

            builder.Property(x => x.Position)
                   .IsRequired()
                   .HasDefaultValue(0);

            builder.Property(x => x.ArchivedAt);

            builder.Property(x => x.DeletedAt);

            builder.HasOne<Users>()
                   .WithMany()
                   .HasForeignKey(x => x.CreatedBy)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne<Users>()
                   .WithMany()
                   .HasForeignKey(x => x.ArchivedBy)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne<Users>()
                   .WithMany()
                   .HasForeignKey(x => x.DeletedBy)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne<Board>()
    .WithMany()
    .HasForeignKey(x => x.boardId)
    .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
