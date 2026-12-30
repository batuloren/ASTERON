using Asteron.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteron.DataAccess.Configurations.Boards
{
    public class BoardTagConfiguration : IEntityTypeConfiguration<BoardTag>
    {
        public void Configure(EntityTypeBuilder<BoardTag> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                   .HasMaxLength(64);

            builder.Property(x => x.CreatedAt)
                   .IsRequired();

            builder.HasOne<Board>()
                   .WithMany()
                   .HasForeignKey(x => x.boardId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne<Users>()
                   .WithMany()
                   .HasForeignKey(x => x.CreatedBy)
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
