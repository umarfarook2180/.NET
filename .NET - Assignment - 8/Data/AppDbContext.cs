using Microsoft.EntityFrameworkCore;
using ProjectTracker.Models;
using System;

namespace ProjectTracker.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Project> Projects { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Project>().HasData(
                new Project
                {
                    Id = 1,
                    Title = "Seed Project",
                    Description = "This is a seeded project.",
                    StartDate = new DateTime(2024, 1, 1)
                }
            );
        }
    }
}