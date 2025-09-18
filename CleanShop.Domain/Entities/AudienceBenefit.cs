using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CleanShop.Domain.Entities
{
    public class AudienceBenefit
    {
    public Guid AudienceId { get; private set; }
    public Guid BenefitId { get; private set; }

    protected AudienceBenefit() { }

    public AudienceBenefit(Guid audienceId, Guid benefitId)
    {
        AudienceId = audienceId;
        BenefitId = benefitId;
    }
    }
}