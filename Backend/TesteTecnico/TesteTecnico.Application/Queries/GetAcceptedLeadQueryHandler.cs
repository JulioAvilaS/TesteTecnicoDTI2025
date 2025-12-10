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

        public async Task<IEnumerable<LeadAcceptedDTO>> Handle(GetAcceptedLeadQuery request, CancellationToken cancellationToken)
        {
            IEnumerable<LeadAcceptedDTO> _acceptedLeads = await _dbContext.Leads
                .Where(l => l.Status == LeadStatus.Accepted)
                .Select(l => new LeadAcceptedDTO
                {
                    Id = l.Id,
                    ContactFirstName = l.ContactFirstName,
                    DateCreated = l.DateCreated,
                    Suburb = l.Suburb,
                    Category = l.Category,
                    Description = l.Description,
                    ContactFullName = l.ContactFulllName,
                    ContactPhoneNumber = l.PhoneNumber,
                    ContactEmail = l.Email,
                    FinalPrice = l.FinalPrice,
                })
                .ToListAsync(cancellationToken);

            return _acceptedLeads;
        }
    }
}
