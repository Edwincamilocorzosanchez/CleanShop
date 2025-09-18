using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CleanShop.Domain.Entities
{
    public class Customer
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public string Name { get; private set; } = string.Empty;
        public string? Cellphone { get; private set; }
        public string? Email { get; private set; }
        public string? Address { get; private set; }
        public int AudienceId { get; private set; }
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
        protected Customer() { }
        public Customer(string name, int audienceId, string? cellphone = null, string? email = null, string? address = null)
        {
            Name = name;
            AudienceId = audienceId;
            Cellphone = cellphone;
            Email = email;
            Address = address;
        }
        public void UpdateContact(string? cellphone, string? email)
        {
            Cellphone = cellphone;
            Email = email;
        }

    }
}