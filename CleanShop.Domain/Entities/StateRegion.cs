using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CleanShop.Domain.Entities
{
    public class StateRegion
    {
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Name { get; private set; } = string.Empty;
    public Guid CountryId { get; private set; }

    protected StateRegion() { }

    public StateRegion(string name, Guid countryId)
    {
        Name = name;
        CountryId = countryId;
    }

    public void UpdateName(string newName) => Name = newName;
    }
}