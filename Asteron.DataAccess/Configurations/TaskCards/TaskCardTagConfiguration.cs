using Asteron.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteron.DataAccess.Configurations.TaskCards
{
    public class TaskCardTagConfiguration : IEntityTypeConfiguration<TaskCardTag>
    {
        public void Configure(EntityTypeBuilder<TaskCardTag> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name);

            builder.Property(x => x.CreatedAt).IsRequired();

            builder.HasOne<Users>()
                   .WithMany()
                   .HasForeignKey(x => x.CreatedBy)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne<TaskCard>()
                   .WithMany()
                   .HasForeignKey(x => x.taskCardId)
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
