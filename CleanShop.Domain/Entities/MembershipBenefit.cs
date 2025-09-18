using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CleanShop.Domain.Entities
{
    public class MembershipBenefit
    {
    public Guid MembershipPeriodId { get; private set; }
    public Guid BenefitId { get; private set; }

    protected MembershipBenefit() { }

    public MembershipBenefit(Guid membershipPeriodId, Guid benefitId)
    {
        MembershipPeriodId = membershipPeriodId;
        BenefitId = benefitId;
    }
    }
}