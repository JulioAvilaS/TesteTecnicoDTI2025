using MediatR;
using Microsoft.EntityFrameworkCore;
using TesteTecnico.Application.DTOs;
using TesteTecnico.Domain.Aggregates;
using TesteTecnico.Infrastructure.Data;

namespace TesteTecnico.Application.Queries
{
    public class GetAcceptedLeadQueryHandler : IRequestHandler<GetAcceptedLeadQuery, IEnumerable<LeadAcceptedDTO>>
    {
        private readonly LeadDbContext _dbContext;

        public GetAcceptedLeadQueryHandler(LeadDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<LeadAcceptedDTO>> Handle(GetAcceptedLeadQuery request, CancellationToken cancellationToken)
        {
            var _acceptedLeads = await _dbContext.Leads
                .Where(l => l.Status == LeadStatus.Accepted)
                .Select(l => new LeadAcceptedDTO
                {
                    Id = l.Id,
                    DateCreated = l.DateCreated,
                    Suburb = l.Suburb,
                    Category = l.Category,
                    Description = l.Description,
                    ContactFullName = l.ContactFullName,
                    ContactPhoneNumber = l.ContactPhoneNumber,
                    ContactEmail = l.ContactEmail,
                    FinalPrice = l.FinalPrice,
                })
                .ToListAsync(cancellationToken);

            return _acceptedLeads;
        }
    }
}
