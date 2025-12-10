using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace TesteTecnico.Application.Commands
{
    public record AcceptLeadCommand(
        long LeadId,
        string ContactFullName,
        long ContactPhoneNumber,
        string ContactEmail
        ) : IRequest;
}
