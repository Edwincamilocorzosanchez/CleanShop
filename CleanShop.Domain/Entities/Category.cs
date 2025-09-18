using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CleanShop.Domain.Entities
{
    public class Category
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public string Description { get; private set; } = string.Empty;
        protected Category() { }
        public Category(string description)
        {
            Description = description;

        }
        public void UpdateDescription(string newDescription) => Description = newDescription;

    }
}