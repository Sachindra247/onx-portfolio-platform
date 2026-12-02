using OnXPortfolio.Domain.Certifications;
using OnXPortfolio.Domain.Vendors;

namespace OnXPortfolio.Application.Vendors;

public sealed partial class VendorComplianceCalculationService
{
    public VendorComplianceCalculationResult Calculate(
        VendorComplianceRequirement requirement,
        IEnumerable<Certification> certifications,
        VendorComplianceEligibilityRule? rule,
        DateOnly asOfDate)
    {
        var baseline = Calculate(requirement);

        if (baseline.Status != VendorComplianceCalculationStatus.RulesNotConfigured)
            return baseline;

        if (rule is null)
            return baseline;

        if (requirement.RequirementType == VendorComplianceRequirementType.Competencies)
            return baseline;

        if (rule.VendorId != requirement.VendorId ||
            rule.RequirementType != requirement.RequirementType)
        {
            return new VendorComplianceCalculationResult
            {
                Status = VendorComplianceCalculationStatus.RulesNotConfigured,
                Message = "The eligibility rule does not match the requirement."
            };
        }

        var eligibleTypes = rule.EligibleCertificationTypes
            .Where(type => !string.IsNullOrWhiteSpace(type))
            .Select(type => type.Trim())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        if (eligibleTypes.Count == 0)
            return baseline;

        ArgumentNullException.ThrowIfNull(certifications);

        if (requirement.PeriodStart > requirement.PeriodEnd ||
            asOfDate < requirement.PeriodStart)
        {
            return new VendorComplianceCalculationResult
            {
                Status = VendorComplianceCalculationStatus.InsufficientData,
                Message = "The reporting period is not valid for this calculation."
            };
        }

        var evaluationDate = asOfDate > requirement.PeriodEnd
            ? requirement.PeriodEnd
            : asOfDate;

        var eligiblePeople = new HashSet<Guid>();

        foreach (var certification in certifications)
        {
            if (certification.VendorId != requirement.VendorId ||
                certification.Status != CertificationStatus.Complete)
                continue;

            if (certification.DateCompleted.HasValue &&
                certification.DateCompleted.Value > evaluationDate)
                continue;

            if (certification.ExpiryDate.HasValue &&
                certification.ExpiryDate.Value < evaluationDate)
                continue;

            if (rule.RequireCompletionWithinPeriod &&
                certification.DateCompleted.HasValue &&
                certification.DateCompleted.Value < requirement.PeriodStart)
                continue;

            if (string.IsNullOrWhiteSpace(certification.CertificationType))
                return InsufficientCertificationData(
                    "Potentially eligible certifications are missing classification.");

            if (!eligibleTypes.Contains(certification.CertificationType.Trim()))
                continue;

            if (!certification.DateCompleted.HasValue)
                return InsufficientCertificationData(
                    "Eligible certifications are missing completion dates.");

            if (!certification.ExpiryDate.HasValue &&
                !rule.AllowMissingExpiryDate)
                return InsufficientCertificationData(
                    "Eligible certifications are missing expiry dates.");

            if (!certification.CertificationPersonId.HasValue ||
                certification.CertificationPersonId.Value == Guid.Empty)
                return InsufficientCertificationData(
                    "Eligible certifications are missing person identifiers.");

            eligiblePeople.Add(certification.CertificationPersonId.Value);
        }

        return new VendorComplianceCalculationResult
        {
            Status = VendorComplianceCalculationStatus.Calculated,
            CalculatedActualValue = eligiblePeople.Count,
            EffectiveActualValue = eligiblePeople.Count
        };
    }

    private static VendorComplianceCalculationResult
        InsufficientCertificationData(string message)
    {
        return new VendorComplianceCalculationResult
        {
            Status = VendorComplianceCalculationStatus.InsufficientData,
            Message = message
        };
    }
}
