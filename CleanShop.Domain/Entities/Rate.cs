using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CleanShop.Domain.Entities
{
    public class Rate
    {
    public Guid CustomerId { get; private set; }
    public Guid CompanyId { get; private set; }
    public Guid PollId { get; private set; }
    public DateTime DateRating { get; private set; } = DateTime.UtcNow;
    public double Rating { get; private set; }

    protected Rate() { }

    public Rate(Guid customerId, Guid companyId, Guid pollId, double rating)
    {
        CustomerId = customerId;
        CompanyId = companyId;
        PollId = pollId;
        Rating = rating;
    }

    public void UpdateRating(double newRating)
    {
        Rating = newRating;
        DateRating = DateTime.UtcNow;
    }
    }
}