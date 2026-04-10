using Lab1.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab1.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Log> Logs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Log>(entity =>
            {
                entity.ToTable("Logs");
                entity.HasKey(x => x.Id);

                entity.Property(x => x.Message);
                entity.Property(x => x.MessageTemplate);
                entity.Property(x => x.Level);
                entity.Property(x => x.TimeStamp);
                entity.Property(x => x.Exception);
                entity.Property(x => x.Properties);
            });


        }
    }

}
