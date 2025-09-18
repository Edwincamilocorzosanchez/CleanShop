using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CleanShop.Domain.Entities
{
    public class TypeIdentification
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public string Description { get; private set; } = string.Empty;
        public string Suffix{ get; private set; } = string.Empty;

        protected TypeIdentification() { }
        public TypeIdentification(string description, string suffix)
        {
            Description = description;
            Suffix = suffix;

        }
        public void UpdateSuffix(string newSuffix) => Suffix = newSuffix;

    }
}