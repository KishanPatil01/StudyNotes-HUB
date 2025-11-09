using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using OnlineNotesPortal.Core.Enums;
using OnlineNotesPortal.Core.Models;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace OnlineNotesPortal.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Note> Notes => Set<Note>();
        public DbSet<Rating> Ratings => Set<Rating>();
        public DbSet<DownloadLog> DownloadLogs => Set<DownloadLog>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Convert Enum to int
            builder.Entity<Note>()
                .Property(n => n.Status)
                .HasConversion<int>();

            // Prevent duplicate ratings per user per note
            builder.Entity<Rating>()
                .HasIndex(r => new { r.NoteId, r.UserId })
                .IsUnique();
        }
    }
}
