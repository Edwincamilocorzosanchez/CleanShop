using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CleanShop.Domain.Entities
{
    public class Country
    {
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Name { get; private set; } = string.Empty;

    protected Country() { }

    public Country(string name)
    {
        Name = name;
    }

    public void UpdateName(string newName) => Name = newName;
    }
}