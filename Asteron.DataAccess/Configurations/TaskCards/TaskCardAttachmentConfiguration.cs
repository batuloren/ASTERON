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
    public class TaskCardAttachmentConfiguration : IEntityTypeConfiguration<TaskCardAttachment>
    {
        public void Configure(EntityTypeBuilder<TaskCardAttachment> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.FileName);

            builder.Property(x => x.FullPath);

            builder.HasOne<TaskCard>()
                   .WithMany()
                   .HasForeignKey(x => x.taskCardId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
