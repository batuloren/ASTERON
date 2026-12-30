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
    public class BoardMemberConfiguration : IEntityTypeConfiguration<BoardMembers>
    {
        public void Configure(EntityTypeBuilder<BoardMembers> builder)
        {
            builder.HasKey(x => x.Id );

            builder.Property(x => x.CreatedAt)
                   .IsRequired();

            builder.HasOne<Users>()
                  .WithMany()
                  .HasForeignKey(x => x.userId);

            builder.HasOne<Users>()
                   .WithMany()
                   .HasForeignKey(x => x.CreatedBy)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne<Board>()
                   .WithMany()
                   .HasForeignKey(x => x.boardId)
                   .OnDelete(DeleteBehavior.NoAction);

        }
    }
}
