using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TesteTecnico.Application.DTOs
{
    public record LeadAcceptedDTO()
    {
        public long Id {  get; init; }

        public string ContactFirstName {  get; init; }
        public DateTime DateCreated { get; init; }
        public string Suburb { get; init; }
        public string Category { get; init; }
        public string Description { get; init; }
        public string? ContactFullName { get; init; }
        public string? ContactPhoneNumber { get; init; }
        public string? ContactEmail { get; init; }
        public decimal? FinalPrice { get; init; }
    }
}
