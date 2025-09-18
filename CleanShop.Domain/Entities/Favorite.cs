using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CleanShop.Domain.Entities
{
    public class Favorite
    {
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid CustomerId { get; private set; }
    public Guid CompanyId { get; private set; }

    protected Favorite() { }

    public Favorite(Guid customerId, Guid companyId)
    {
        CustomerId = customerId;
        CompanyId = companyId;
    }
    }
}