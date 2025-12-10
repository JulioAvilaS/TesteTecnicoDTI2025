using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TesteTecnico.Domain.Aggregates;
using TesteTecnico.Domain.Interfaces;

namespace TesteTecnico.Infrastructure.Data
{
    internal class LeadRepository : ILeadRepository
    {
        private readonly LeadDbContext _dbContext;

        public LeadRepository(LeadDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Lead> GetByIdAsync(long leadId)
        {
            return await _dbContext.Leads
                .FirstOrDefaultAsync(l => l.Id == leadId);
        }

        public async Task SaveChangesAsync()
        {
            await _dbContext.SaveChangesAsync();
        }

        public Task Update(Lead lead)
        {
            return Task.CompletedTask;
        }
    }
}
