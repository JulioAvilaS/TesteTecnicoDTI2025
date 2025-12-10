using MediatR;
using TesteTecnico.Application.DTOs;

namespace TesteTecnico.Application.Queries
{
    public record GetAcceptedLeadQuery() : IRequest<IEnumerable<LeadAcceptedDTO>>;
}
