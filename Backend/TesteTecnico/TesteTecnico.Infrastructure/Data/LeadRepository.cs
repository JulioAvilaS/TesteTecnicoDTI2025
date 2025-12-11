using Microsoft.EntityFrameworkCore;
using TesteTecnico.Domain.Aggregates;
using TesteTecnico.Domain.Interfaces;

namespace TesteTecnico.Infrastructure.Data
{
    public class LeadRepository : ILeadRepository
    {
        private readonly LeadDbContext _dbContext;

        public LeadRepository(LeadDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IUnitOfWork UnitOfWork => _dbContext;
        public async Task<Lead> GetByIdAsync(long leadId)
        {
            return await _dbContext.Leads
                .FirstOrDefaultAsync(l => l.Id == leadId);
        }

        public async Task<IEnumerable<Lead>> GetByStatusAsync(LeadStatus status)
        {
            return await _dbContext.Leads
                .Where(l => l.Status == status)
                .ToListAsync();
        }

        public async Task<IEnumerable<Lead>> GetInvitedLeadsOrderedAsync()
        {
            return await _dbContext.Leads
                .Where(l => l.Status == LeadStatus.Pending)
                .OrderByDescending(l => l.DateCreated)
                .ToListAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _dbContext.SaveChangesAsync();
        }

        public Task Update(Lead lead)
        {
            _dbContext.Entry(lead).State = EntityState.Modified;
            return Task.CompletedTask;
        }
    }
}