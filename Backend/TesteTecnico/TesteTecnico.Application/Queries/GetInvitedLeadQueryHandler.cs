using MediatR;
using Microsoft.EntityFrameworkCore;
using TesteTecnico.Application.DTOs;
using TesteTecnico.Domain.Aggregates;
using TesteTecnico.Infrastructure.Data;

namespace TesteTecnico.Application.Queries
{
    public class GetInvitedLeadQueryHandler : IRequestHandler<GetInvitedLeadQuery, IEnumerable<LeadInvitedDTO>>
    {
        private readonly LeadDbContext _dbContext;

        public async Task<IEnumerable<LeadInvitedDTO>> Handle(GetInvitedLeadQuery request, CancellationToken cancellationToken)
        {
            IEnumerable<LeadInvitedDTO> _pendingLeads = await _dbContext.Leads
                .Where(l => l.Status == LeadStatus.Pending)
                .Select(l => new LeadInvitedDTO{
                    Id = l.Id,
                    ContactFirstName = l.ContactFirstName,
                    DateCreated = l.DateCreated,
                    Suburb = l.Suburb,
                    Category = l.Category,
                    Description = l.Description,
                })
                .ToListAsync(cancellationToken);

            return _pendingLeads;
        }
    }
}
