using OnXPortfolio.Domain.Vendors;

namespace OnXPortfolio.Application.Vendors;

public sealed partial class VendorComplianceCalculationService
{
    public VendorComplianceCalculationResult Calculate(
        VendorComplianceRequirement requirement)
    {
        ArgumentNullException.ThrowIfNull(requirement);

        if (requirement.ActualValueSource ==
            VendorComplianceActualValueSource.Manual)
        {
            return new VendorComplianceCalculationResult
            {
                Status = VendorComplianceCalculationStatus.Manual,
                CalculatedActualValue = null,
                EffectiveActualValue = requirement.ActualValue
            };
        }

        if (requirement.ActualValueSource !=
            VendorComplianceActualValueSource.CertificationTracker)
        {
            return new VendorComplianceCalculationResult
            {
                Status =
                    VendorComplianceCalculationStatus.UnsupportedRequirement,
                Message = "The calculation source is not supported."
            };
        }

        if (requirement.RequirementType is not
            (VendorComplianceRequirementType.TechnicalSales or
             VendorComplianceRequirementType.CertifiedEngineers or
             VendorComplianceRequirementType.Competencies))
        {
            return new VendorComplianceCalculationResult
            {
                Status = VendorComplianceCalculationStatus.UnsupportedRequirement,
                Message = "Automatic calculation is not supported for this requirement type."
            };
        }

        return new VendorComplianceCalculationResult
        {
            Status = VendorComplianceCalculationStatus.RulesNotConfigured,
            Message = "Certification eligibility rules have not been configured."
        };
    }
}
