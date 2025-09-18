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
        public string Detail { get; private set; } = string.Empty;
        public decimal Price { get; private set; }
        public string? Image { get; private set; }
        public int TypeProductId { get; private set; }
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
        protected Product() { }
        public Product(string name, string detail, decimal price, int typeProductId, string? image = null)
        {
            Name = name;
            Detail = detail;
            Price = price;
            TypeProductId = typeProductId;
            Image = image;
        }
        public void UpdatePrice(decimal newPrice) => Price = newPrice;
        public void UpdateDetail(string newDetail) => Detail = newDetail;

    }
}