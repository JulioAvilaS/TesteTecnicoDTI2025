using MediatR;
using TesteTecnico.Domain.Aggregates;
using TesteTecnico.Domain.Interfaces;
using static System.Net.Mime.MediaTypeNames;

namespace TesteTecnico.Application.Commands
{
    public class AcceptLeadCommandHandler : IRequestHandler<AcceptLeadCommand>
    {
        private readonly ILeadRepository _leadRepository;
        private readonly IEmailService _emailService;
        public AcceptLeadCommandHandler(ILeadRepository leadRepository, IEmailService emailService)
        {
            _leadRepository = leadRepository;
            _emailService = emailService;
        }

        public async Task Handle(AcceptLeadCommand request, CancellationToken cancellationToken)
        {
            Lead lead = await _leadRepository.GetByIdAsync(request.LeadId);

            if (lead == null) 
            {
                throw new InvalidOperationException($"Lead ID {request.LeadId} not found");
            }

            lead.Accept();

            await _leadRepository.Update(lead);
            await _leadRepository.SaveChangesAsync();

            var emailBody = $"Lead with ID: {lead.Id} accepted. To contact the owner, send a email to {lead.ContactEmail}";

            await _emailService.SendEmailAsync(
            to: "vendas@test.com",
            subject: "Congratulations! You accepted great lead.",
            body: emailBody
        );
        }
    }
}
