using Microsoft.EntityFrameworkCore;
using MyWebsite.Models;

namespace MyWebsite.Data
{
    public class MyWebsiteContext : DbContext
    {
        public MyWebsiteContext(DbContextOptions<MyWebsiteContext> options) : base(options)
        {
        }

        public DbSet<Person> People { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Person>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Description).HasMaxLength(500);
            });

            // Seed with sample data
            modelBuilder.Entity<Person>().HasData(
                new Person
                {
                    Id = 1,
                    Name = "Micah Grabenstein",
                    Description = "Software Developer passionate about creating innovative web applications. Specializing in C#, .NET, and modern web technologies.",
                    CreatedDate = null
                }
            );
        }
    }
}