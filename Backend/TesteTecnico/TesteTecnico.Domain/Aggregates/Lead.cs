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
        public DateTime DateCreated { get; private set; }
        public string Suburb { get; private set; }
        public string Category { get; private set; }
        public long Id { get; private set; }
        public string Description { get; private set; }
        public decimal Price { get; private set; }
        public string ContactFullName { get; private set; }
        public string ContactPhoneNumber { get; private set; }
        public string ContactEmail { get; private set; }
        public decimal? FinalPrice { get; private set; }

        protected Lead(){}

        private Lead(
            long id,DateTime dateCreated,string suburb,string category,string description,decimal price, string contactFullName,
            string contactPhoneNumber,string contactEmail, LeadStatus status, decimal? finalPrice)
        {
            Id = id;
            DateCreated = dateCreated;
            Suburb = suburb;
            Category = category;
            Description = description;
            Price = price;
            ContactFullName = contactFullName;
            ContactPhoneNumber = contactPhoneNumber;
            ContactEmail = contactEmail;
            Status = status;
            FinalPrice = finalPrice;
        }
        public Lead(string contactName, string suburb, string category, string description, decimal price, string contactFullName, string contactPhoneNumber, string contactEmail) 
        {

            if (string.IsNullOrWhiteSpace(contactFullName)) throw new ArgumentException("Nome completo não pode ser vazio.", nameof(contactFullName));

            ContactFullName = contactFullName;
            ContactPhoneNumber = contactPhoneNumber;
            ContactEmail = contactEmail;

            Suburb = suburb;
            Category = category;
            Description = description;
            Price = price;

            Status = LeadStatus.Pending;
            DateCreated = DateTime.UtcNow; 
        }
        public void Accept()
        {
            if (!(Status == LeadStatus.Pending))
            {
                throw new InvalidOperationException();
            }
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
