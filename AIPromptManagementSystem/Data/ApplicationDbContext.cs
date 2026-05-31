using AIPromptManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace AIPromptManagementSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Prompt> Prompts { get; set; }
        public DbSet<PromptVersion> PromptVersions { get; set; }
        public DbSet<PromptRating> PromptRatings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<PromptRating>()
                .HasIndex(r => new { r.PromptId, r.UserName })
                .IsUnique();
        }
    }
}