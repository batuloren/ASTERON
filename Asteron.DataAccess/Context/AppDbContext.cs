using Asteron.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteron.DataAccess.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Users> User { get; set; }
        public DbSet<Workspace> Workspaces { get; set; }
        public DbSet<WorkspaceMember> WorkspaceMember { get; set; }
        public DbSet<WorkspaceTag> WorkspaceTag { get; set; }
        public DbSet<Board> Board { get; set; }
        public DbSet<BoardMembers> BoardMember { get; set; }
        public DbSet<BoardTag> BoardTag { get; set; }
        public DbSet<List> List { get; set; }
        public DbSet<TaskCard> TaskCard { get; set; }
        public DbSet<TaskCardMember> TaskCardMember { get; set; }
        public DbSet<TaskCardTag> TaskCardTag { get; set; }
        public DbSet<TaskCardAttachment> TaskCardAttachment { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        }
    }
}
