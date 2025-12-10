using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TesteTecnico.Domain.Aggregates
{
    public class Lead
    {
        public LeadStatus Status { get; private set; }
        public string ContactFirstName { get; private set; }
        public DateTime DateCreated { get; private set; }
        public string Suburb { get; private set; }
        public string Category { get; private set; }
        public long Id { get; private set; }
        public string Description { get; private set; }
        public decimal Price { get; private set; }
        public string? ContactFulllName { get; private set; }
        public long? PhoneNumber { get; private set; }
        public string? Email { get; private set; }
        public decimal? FinalPrice { get; private set; }

        protected Lead(){}
        public Lead(string contactName, string suburb, string category, string description, decimal price) 
        {
            Status = LeadStatus.Pending;
            DateCreated = DateTime.Now;
            ContactFirstName = contactName;
            Suburb = suburb;
            Category = category;
            Description = description;
            Price = price;
        }
        public void Accept(string contactFullName, long phoneNumber, string email)
        {
            if (!(Status == LeadStatus.Pending))
            {
                throw new InvalidOperationException();
            }
            PhoneNumber = phoneNumber;
            Email = email;
            ContactFulllName = contactFullName;
            Status = LeadStatus.Accepted;

            FinalPrice = Price;
            if (Price > 500) FinalPrice = Price * 0.90M;
        }
        public void Decline()
        {
            if (!(Status == LeadStatus.Pending))
            {
                throw new InvalidOperationException();
            }
            Status = LeadStatus.Declined;
        }
        
    }
}
