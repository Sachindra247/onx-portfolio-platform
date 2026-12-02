using OnXPortfolio.Domain.Vendors;

namespace OnXPortfolio.Application.Vendors;

public sealed class VendorComplianceEligibilityRule
{
    public Guid VendorId { get; init; }

    public VendorComplianceRequirementType RequirementType { get; init; }

    public IReadOnlyCollection<string> EligibleCertificationTypes
        { get; init; } = Array.Empty<string>();

    public bool AllowMissingExpiryDate { get; init; }

    public bool RequireCompletionWithinPeriod { get; init; }
}
