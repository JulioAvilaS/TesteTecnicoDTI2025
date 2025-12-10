using Microsoft.EntityFrameworkCore;
using TesteTecnico.Domain.Aggregates;


namespace TesteTecnico.Infrastructure.Data
{
    public class LeadDbContext : DbContext
    {
        public LeadDbContext(DbContextOptions<LeadDbContext> options) : base(options) { }

        public DbSet<Lead> Leads { get; set; }
    }
}
