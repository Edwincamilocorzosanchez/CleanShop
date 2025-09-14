using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CleanShop.Domain.ValueObjects;

namespace CleanShop.Domain.Entities
{
    public class Product
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public string Name { get; private set; } = string.Empty;
        public Sku? Sku { get; private set; }
        public decimal Price { get; private set; }
        public int Stock { get; private set; }
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

        protected Product() { }
        public Product(string name, Sku sku, decimal price, int stock)
        {
            Name = name;
            Sku = sku;
            Price = price;
            Stock = stock;
        }

        public void UpdatePrice(decimal newPrice) => Price = newPrice;
    }
}