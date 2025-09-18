using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CleanShop.Domain.Entities
{
    public class QualityProduct
    {
    public Guid ProductId { get; private set; }
    public Guid CustomerId { get; private set; }
    public Guid PollId { get; private set; }
    public Guid CompanyId { get; private set; }
    public DateTime DateRating { get; private set; } = DateTime.UtcNow;
    public double Rating { get; private set; }

    protected QualityProduct() { }

    public QualityProduct(Guid productId, Guid customerId, Guid pollId, Guid companyId, double rating)
    {
        ProductId = productId;
        CustomerId = customerId;
        PollId = pollId;
        CompanyId = companyId;
        Rating = rating;
    }

    public void UpdateRating(double newRating)
    {
        Rating = newRating;
        DateRating = DateTime.UtcNow;
    }
    }
}