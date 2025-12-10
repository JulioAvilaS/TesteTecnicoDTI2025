using MediatR;
using TesteTecnico.Application.DTOs;

namespace TesteTecnico.Application.Queries
{
    public record GetInvitedLeadQuery() : IRequest<IEnumerable<LeadInvitedDTO>>;
}
