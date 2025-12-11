using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TesteTecnico.Application.DTOs
{
    public record LeadInvitedDTO()
    {
        public long Id { get; init; }

        public string ContactFirstName { get; init; }
        public DateTime DateCreated { get; init; }
        public string Suburb { get; init; }
        public string Category { get; init; }
        public string Description { get; init; }
        public decimal Price { get; init; }
    }
}
