using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CleanShop.Domain.Entities
{
    public class Membership
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public string Name { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
        protected Membership() { }
        public Membership(string name, string description)
        {
            Name = name;
            Description = description;
        }
        public void UpdateDescription(string newDescription) => Description = newDescription;
    }
}