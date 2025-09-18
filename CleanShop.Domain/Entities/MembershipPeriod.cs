using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CleanShop.Domain.Entities
{
    public class MembershipPeriod
    {
    public Guid MembershipId { get; private set; }
    public Guid PeriodId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public string? CompanyId { get; private set; }

    protected MembershipPeriod() { }

    public MembershipPeriod(Guid membershipId, Guid periodId, string name, string description, decimal price, string companyId)
    {
        MembershipId = membershipId;
        PeriodId = periodId;
        Name = name;
        Description = description;
        Price = price;
        CompanyId = companyId;
    }

    public void UpdatePrice(decimal newPrice) => Price = newPrice;
    }
}