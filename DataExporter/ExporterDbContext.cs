using DataExporter.Model;
using Microsoft.EntityFrameworkCore;


namespace DataExporter
{
    public class ExporterDbContext : DbContext
    {
        public DbSet<Policy> Policies { get; set; }
        //Added Notes to db context
        public DbSet<Note> Notes { get; set; }

        public ExporterDbContext(DbContextOptions<ExporterDbContext> options) : base(options)
        { 
        }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseInMemoryDatabase("ExporterDb");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //Added one-to-many relation
            modelBuilder.Entity<Policy>()
                .HasMany(p => p.Notes)
                .WithOne()
                .HasForeignKey(n => n.PolicyId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Policy>().HasData(new Policy() { Id = 1, PolicyNumber = "HSCX1001", Premium = 200, StartDate = new DateTime(2024, 4, 1) },
                new Policy() { Id = 2, PolicyNumber = "HSCX1002", Premium = 153, StartDate = new DateTime(2024, 4, 5) },
                new Policy() { Id = 3, PolicyNumber = "HSCX1003", Premium = 220, StartDate = new DateTime(2024, 3, 10) },
                new Policy() { Id = 4, PolicyNumber = "HSCX1004", Premium = 200, StartDate = new DateTime(2024, 5, 1) },
                new Policy() { Id = 5, PolicyNumber = "HSCX1005", Premium = 100, StartDate = new DateTime(2024, 4, 1) });
            //Added seeds
            modelBuilder.Entity<Note>().HasData(
                new Note { Id = 1, Text = "Policy 1 - First note", PolicyId = 1 },
                new Note { Id = 2, Text = "Policy 1 - Second note", PolicyId = 1 },
                new Note { Id = 3, Text = "Policy 2 - First note", PolicyId = 2 },
                new Note { Id = 4, Text = "Policy 3 - First note", PolicyId = 3 }
            );


            base.OnModelCreating(modelBuilder);
        }
    }
}
