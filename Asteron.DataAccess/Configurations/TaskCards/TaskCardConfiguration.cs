using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Asteron.DataAccess.Entities;

namespace Asteron.DataAccess.Configurations.TaskCards
{
    public class TaskCardConfiguration : IEntityTypeConfiguration<TaskCard>
    {
        public void Configure(EntityTypeBuilder<TaskCard> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name);

            builder.Property(x => x.Description)
                   .HasMaxLength(256);

            builder.Property(x => x.Priority);

            builder.Property(x => x.DueDate);

            builder.Property(x => x.Position);

            builder.Property(x => x.CreatedAt)
                   .IsRequired();

            builder.Property(x => x.DoneAt);

            builder.Property(x => x.DeletedAt);

            builder.Property(x => x.ArchivedAt);

            builder.HasOne<List>()
                   .WithMany()
                   .HasForeignKey(x => x.listId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne<Users>()
                   .WithMany()
                   .HasForeignKey(x => x.CreatedBy)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne<Users>()
                   .WithMany()
                   .HasForeignKey(x => x.DeletedBy)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne<Users>()
                   .WithMany()
                   .HasForeignKey(x => x.ArchivedBy)
                   .OnDelete(DeleteBehavior.NoAction);

        }
    }
}
