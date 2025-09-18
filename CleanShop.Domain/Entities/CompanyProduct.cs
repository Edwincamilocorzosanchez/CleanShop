using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CleanShop.Domain.Entities
{
    public class CompanyProduct
    {
    public Guid CompanyId { get; private set; }
    public Guid ProductId { get; private set; }
    public decimal Price { get; private set; }
    public Guid UnitMeasureId { get; private set; }

    protected CompanyProduct() { }

    public CompanyProduct(Guid companyId, Guid productId, decimal price, Guid unitMeasureId)
    {
        CompanyId = companyId;
        ProductId = productId;
        Price = price;
        UnitMeasureId = unitMeasureId;
    }

    public void UpdatePrice(decimal newPrice) => Price = newPrice;
    }
}