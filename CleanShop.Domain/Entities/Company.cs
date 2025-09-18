using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CleanShop.Domain.Entities
{
    public class Company
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public string Name { get; private set; } = string.Empty;
        public string Type { get; private set; } = string.Empty;
        public string? Cellphone { get; private set; }
        public string? Email { get; private set; }
        public int CategoryId { get; private set; }
        public int CityId { get; private set; }
        public int CountryId { get; private set; }
        public int TypeIdentificationId { get; private set; }
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
        protected Company() { }
        public Company(string name, string type, int categoryId, int cityId, int countryId, int typeIdentificationId, string? cellphone = null, string? email = null)
        {
            Name = name;
            Type = type;
            CategoryId = categoryId;
            CityId = cityId;
            CountryId = countryId;
            TypeIdentificationId = typeIdentificationId;
            Cellphone = cellphone;
            Email = email;

        }
        public void UpdateEmail(string newEmail) => Email = newEmail;
        public void UpdateCellphone(string newCellphone)=> Cellphone = newCellphone;
    }
}