using MediatR;
using TesteTecnico.Domain.Interfaces;
using TesteTecnico.Domain.Aggregates;

namespace TesteTecnico.Application.Commands
{
    public class AcceptLeadCommandHandler : IRequestHandler<AcceptLeadCommand>
    {
        private readonly ILeadRepository _leadRepository;
        public AcceptLeadCommandHandler(ILeadRepository leadRepository)
        {
            _leadRepository = leadRepository;
        }

        public async Task Handle(AcceptLeadCommand request, CancellationToken cancellationToken)
        {
            Lead lead = await _leadRepository.GetByIdAsync(request.LeadId);

            if (lead == null) 
            {
                throw new InvalidOperationException();
            }

            lead.Accept(request.ContactFullName, request.ContactPhoneNumber, request.ContactEmail);

            await _leadRepository.Update(lead);
            await _leadRepository.SaveChangesAsync();
        }
    }
}
