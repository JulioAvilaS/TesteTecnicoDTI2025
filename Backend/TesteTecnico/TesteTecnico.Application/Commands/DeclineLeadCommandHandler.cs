using MediatR;
using System.Reflection.Metadata;
using TesteTecnico.Domain.Aggregates;
using TesteTecnico.Domain.Interfaces;

namespace TesteTecnico.Application.Commands
{
    public class DeclineLeadCommandHandler : IRequestHandler<DeclineLeadCommand>
    {
        private readonly ILeadRepository _leadRepository;

        public DeclineLeadCommandHandler(ILeadRepository leadRepository)
        {
            _leadRepository = leadRepository;
        }

        public async Task Handle(DeclineLeadCommand request, CancellationToken cancellationToken)
        {
            Lead lead = await _leadRepository.GetByIdAsync(request.LeadId);

            if (lead == null)
            {
                throw new InvalidOperationException($"Lead ID {request.LeadId} not found");
            }

            lead.Decline();

            await _leadRepository.Update(lead);
            await _leadRepository.SaveChangesAsync();
        }
    }
}
