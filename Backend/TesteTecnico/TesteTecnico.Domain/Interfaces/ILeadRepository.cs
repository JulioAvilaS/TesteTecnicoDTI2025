using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TesteTecnico.Domain.Aggregates;

namespace TesteTecnico.Domain.Interfaces
{
    public interface ILeadRepository
    {
        IUnitOfWork UnitOfWork { get; }
        Task<Lead> GetByIdAsync(long leadId);
        Task SaveChangesAsync();
        Task Update(Lead lead);
        Task<IEnumerable<Lead>> GetByStatusAsync(LeadStatus status);
        Task<IEnumerable<Lead>> GetInvitedLeadsOrderedAsync();
    }
}
