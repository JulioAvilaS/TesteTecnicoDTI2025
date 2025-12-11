using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TesteTecnico.Infrastructure.Data
{
    internal class LeadDbContextFactory : IDesignTimeDbContextFactory<LeadDbContext>
    {
        public LeadDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<LeadDbContext>();

            var connectionString = "Server=localhost;Database=LeadsDb;User Id=SA;Password=123456;Encrypt=False;TrustServerCertificate=True";

            optionsBuilder.UseSqlServer(connectionString);

            return new LeadDbContext(optionsBuilder.Options);
        }
    }
}
