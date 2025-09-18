using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CleanShop.Domain.Entities
{
    public class CityOrMunicipality
    {
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Name { get; private set; } = string.Empty;
    public Guid StateRegionId { get; private set; }

    protected CityOrMunicipality() { }

    public CityOrMunicipality(string name, Guid stateRegionId)
    {
        Name = name;
        StateRegionId = stateRegionId;
    }

    public void UpdateName(string newName) => Name = newName;
    }
}