using Microsoft.EntityFrameworkCore;
using TesteTecnico.Domain.Aggregates;
using TesteTecnico.Domain.Interfaces;

namespace TesteTecnico.Infrastructure.Data
{
    public class LeadDbContext : DbContext, IUnitOfWork
    {
        public DbSet<Lead> Leads { get; set; }

        public LeadDbContext(DbContextOptions<LeadDbContext> options) : base(options) { }

        public async Task<bool> CommitAsync(CancellationToken cancellationToken = default)
        {
        
            return await base.SaveChangesAsync(cancellationToken) > 0;
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            modelBuilder.Entity<Lead>(entity =>
            {
                entity.Property(e => e.Price)
                      .HasPrecision(18, 2);

                entity.Property(e => e.FinalPrice)
                      .HasPrecision(18, 2);
            });

            modelBuilder.Entity<Lead>().HasData(
                new
                {
                    Id = 1L,
                    DateCreated = DateTime.Parse("2025-12-08T10:00:00Z"),
                    Suburb = "Manhattan, NY",
                    Category = "Painting",
                    Description = "Need to paint apartment.",
                    Price = 2500.00m,
                    ContactFullName = "Michael Johnson",
                    ContactPhoneNumber = "(212) 555-0101",
                    ContactEmail = "michael.j@email.com",
                    Status = LeadStatus.Pending,
                    FinalPrice = 0.00m
                },
                new
                {
                    Id = 2L,
                    DateCreated = DateTime.Parse("2025-12-08T10:30:00Z"),
                    Suburb = "Hollywood, CA",
                    Category = "Plumbing",
                    Description = "Urgent leak repair.",
                    Price = 750.00m,
                    ContactFullName = "Jessica Davis",
                    ContactPhoneNumber = "(323) 555-0102",
                    ContactEmail = "jessica.davis@email.com",
                    Status = LeadStatus.Pending,
                    FinalPrice = 0.00m
                },
                new
                {
                    Id = 3L,
                    DateCreated = DateTime.Parse("2025-12-08T11:00:00Z"),
                    Suburb = "Miami Beach, FL",
                    Category = "Electrician",
                    Description = "Installation of new light fixtures.",
                    Price = 1200.00m,
                    ContactFullName = "Robert Smith",
                    ContactPhoneNumber = "(305) 555-0103",
                    ContactEmail = "robert.smith@email.com",
                    Status = LeadStatus.Pending,
                    FinalPrice = 0.00m
                },
                new
                {
                    Id = 4L,
                    DateCreated = DateTime.Parse("2025-12-08T11:15:00Z"),
                    Suburb = "Chicago, IL",
                    Category = "Landscaping",
                    Description = "Complete overhaul of a backyard garden.",
                    Price = 3500.00m,
                    ContactFullName = "Emily Wilson",
                    ContactPhoneNumber = "(312) 555-0104",
                    ContactEmail = "emily.wilson@email.com",
                    Status = LeadStatus.Pending,
                    FinalPrice = 0.00m
                },
                new
                {
                    Id = 5L,
                    DateCreated = DateTime.Parse("2025-12-08T11:30:00Z"),
                    Suburb = "Seattle, WA",
                    Category = "Carpentry",
                    Description = "Need custom-built bookshelves.",
                    Price = 1800.00m,
                    ContactFullName = "David Chen",
                    ContactPhoneNumber = "(206) 555-0105",
                    ContactEmail = "david.chen@email.com",
                    Status = LeadStatus.Pending,
                    FinalPrice = 0.00m
                },
                new
                {
                    Id = 6L,
                    DateCreated = DateTime.Parse("2025-12-08T11:45:00Z"),
                    Suburb = "Austin, TX",
                    Category = "HVAC",
                    Description = "Maintenance check for a central AC unit.",
                    Price = 450.00m,
                    ContactFullName = "Sarah Miller",
                    ContactPhoneNumber = "(512) 555-0106",
                    ContactEmail = "sarah.miller@email.com",
                    Status = LeadStatus.Pending,
                    FinalPrice = 0.00m
                },
                new
                {
                    Id = 7L,
                    DateCreated = DateTime.Parse("2025-12-05T12:00:00Z"),
                    Suburb = "Boston, MA",
                    Category = "Roofing",
                    Description = "Minor shingle replacement.",
                    Price = 950.00m,
                    ContactFullName = "John O'Connell",
                    ContactPhoneNumber = "(617) 555-0107",
                    ContactEmail = "john.oconnell@email.com",
                    Status = LeadStatus.Pending,
                    FinalPrice = 0.00m
                },
                new
                {
                    Id = 8L,
                    DateCreated = DateTime.Parse("2025-12-07T13:00:00Z"),
                    Suburb = "Denver, CO",
                    Category = "Cleaning",
                    Description = "Deep clean for a house.",
                    Price = 300.00m,
                    ContactFullName = "Linda Garcia",
                    ContactPhoneNumber = "(720) 555-0108",
                    ContactEmail = "linda.garcia@email.com",
                    Status = LeadStatus.Pending,
                    FinalPrice = 0.00m
                });
        }   
    }
}

