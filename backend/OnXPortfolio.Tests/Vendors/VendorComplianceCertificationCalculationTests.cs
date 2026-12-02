using OnXPortfolio.Application.Vendors;
using OnXPortfolio.Domain.Certifications;
using OnXPortfolio.Domain.Vendors;

namespace OnXPortfolio.Tests.Vendors;

public sealed class VendorComplianceCertificationCalculationTests
{
    private readonly VendorComplianceCalculationService _service = new();

    private static readonly Guid VendorId = Guid.NewGuid();

    private static readonly DateOnly EvaluationDate =
        new(2026, 12, 2);

    private static VendorComplianceRequirement CreateRequirement()
    {
        return new VendorComplianceRequirement
        {
            VendorId = VendorId,
            RequirementType = VendorComplianceRequirementType.CertifiedEngineers,
            ActualValueSource = VendorComplianceActualValueSource.CertificationTracker,
            TargetValue = 10m,
            ActualValue = 12m,
            PeriodStart = new DateOnly(2026, 1, 1),
            PeriodEnd = new DateOnly(2026, 12, 31)
        };
    }

    private static VendorComplianceEligibilityRule CreateRule(
        bool allowMissingExpiry = false,
        bool requireCompletionWithinPeriod = false)
    {
        return new VendorComplianceEligibilityRule
        {
            VendorId = VendorId,
            RequirementType = VendorComplianceRequirementType.CertifiedEngineers,
            EligibleCertificationTypes = new[] { "Technical" },
            AllowMissingExpiryDate = allowMissingExpiry,
            RequireCompletionWithinPeriod = requireCompletionWithinPeriod
        };
    }

    private static Certification CreateCertification(Guid personId)
    {
        return new Certification
        {
            VendorId = VendorId,
            CertificationPersonId = personId,
            CertificationType = "Technical",
            Status = CertificationStatus.Complete,
            DateCompleted = new DateOnly(2026, 6, 1),
            ExpiryDate = new DateOnly(2027, 6, 1)
        };
    }

    [Fact]
    public void Calculate_EligiblePeople_ReturnsCorrectCount()
    {
        var requirement = CreateRequirement();

        var certifications = new[]
        {
            CreateCertification(Guid.NewGuid()),
            CreateCertification(Guid.NewGuid()),
            CreateCertification(Guid.NewGuid())
        };

        var result = _service.Calculate(
            requirement, certifications, CreateRule(), EvaluationDate);

        Assert.Equal(VendorComplianceCalculationStatus.Calculated, result.Status);
        Assert.Equal(3m, result.CalculatedActualValue);
        Assert.Equal(3m, result.EffectiveActualValue);
        Assert.Equal(12m, requirement.ActualValue);
        Assert.Null(result.Message);
    }

    [Fact]
    public void Calculate_DuplicatePerson_CountsOnlyOnce()
    {
        var personId = Guid.NewGuid();

        var certifications = new[]
        {
            CreateCertification(personId),
            CreateCertification(personId),
            CreateCertification(Guid.NewGuid())
        };

        var result = _service.Calculate(
            CreateRequirement(), certifications, CreateRule(), EvaluationDate);

        Assert.Equal(VendorComplianceCalculationStatus.Calculated, result.Status);
        Assert.Equal(2m, result.CalculatedActualValue);
        Assert.Equal(2m, result.EffectiveActualValue);
    }

    [Fact]
    public void Calculate_DifferentVendor_ExcludesCertification()
    {
        var unrelated = CreateCertification(Guid.NewGuid());
        unrelated.VendorId = Guid.NewGuid();

        var certifications = new[]
        {
            CreateCertification(Guid.NewGuid()),
            unrelated
        };

        var result = _service.Calculate(
            CreateRequirement(), certifications, CreateRule(), EvaluationDate);

        Assert.Equal(VendorComplianceCalculationStatus.Calculated, result.Status);
        Assert.Equal(1m, result.CalculatedActualValue);
    }

    [Fact]
    public void Calculate_ClassificationWithDifferentCaseAndSpaces_Matches()
    {
        var certification = CreateCertification(Guid.NewGuid());
        certification.CertificationType = "  tEcHnIcAl  ";

        var result = _service.Calculate(
            CreateRequirement(), new[] { certification },
            CreateRule(), EvaluationDate);

        Assert.Equal(VendorComplianceCalculationStatus.Calculated, result.Status);
        Assert.Equal(1m, result.CalculatedActualValue);
    }

    [Fact]
    public void Calculate_NoMatchingClassification_ReturnsZero()
    {
        var certification = CreateCertification(Guid.NewGuid());
        certification.CertificationType = "Sales";

        var result = _service.Calculate(
            CreateRequirement(), new[] { certification },
            CreateRule(), EvaluationDate);

        Assert.Equal(VendorComplianceCalculationStatus.Calculated, result.Status);
        Assert.Equal(0m, result.CalculatedActualValue);
        Assert.Equal(0m, result.EffectiveActualValue);
        Assert.Null(result.Message);
    }

    [Theory]
    [InlineData(CertificationStatus.InProgress)]
    [InlineData(CertificationStatus.Pending)]
    [InlineData(CertificationStatus.Tbd)]
    [InlineData(CertificationStatus.Expired)]
    [InlineData(CertificationStatus.Archived)]
    public void Calculate_NonCompleteStatus_ExcludesCertification(
        CertificationStatus status)
    {
        var certification = CreateCertification(Guid.NewGuid());
        certification.Status = status;

        var result = _service.Calculate(
            CreateRequirement(), new[] { certification },
            CreateRule(), EvaluationDate);

        Assert.Equal(VendorComplianceCalculationStatus.Calculated, result.Status);
        Assert.Equal(0m, result.CalculatedActualValue);
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(0, 1)]
    [InlineData(1, 1)]
    public void Calculate_ExpiryDate_RespectsInclusiveBoundary(
        int dayOffset, int expected)
    {
        var certification = CreateCertification(Guid.NewGuid());
        certification.ExpiryDate = EvaluationDate.AddDays(dayOffset);

        var result = _service.Calculate(
            CreateRequirement(), new[] { certification },
            CreateRule(), EvaluationDate);

        Assert.Equal(VendorComplianceCalculationStatus.Calculated, result.Status);
        Assert.Equal((decimal)expected, result.CalculatedActualValue);
    }

    [Fact]
    public void Calculate_FutureCompletionDate_ExcludesCertification()
    {
        var certification = CreateCertification(Guid.NewGuid());
        certification.DateCompleted = EvaluationDate.AddDays(1);

        var result = _service.Calculate(
            CreateRequirement(), new[] { certification },
            CreateRule(), EvaluationDate);

        Assert.Equal(VendorComplianceCalculationStatus.Calculated, result.Status);
        Assert.Equal(0m, result.CalculatedActualValue);
    }

    [Theory]
    [InlineData(true, 0)]
    [InlineData(false, 1)]
    public void Calculate_CompletionBeforePeriod_RespectsRule(
        bool requireWithinPeriod, int expected)
    {
        var certification = CreateCertification(Guid.NewGuid());
        certification.DateCompleted = new DateOnly(2025, 12, 31);

        var result = _service.Calculate(
            CreateRequirement(), new[] { certification },
            CreateRule(requireCompletionWithinPeriod: requireWithinPeriod),
            EvaluationDate);

        Assert.Equal(VendorComplianceCalculationStatus.Calculated, result.Status);
        Assert.Equal((decimal)expected, result.CalculatedActualValue);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Calculate_MissingClassification_ReturnsInsufficientData(
        string? classification)
    {
        var certification = CreateCertification(Guid.NewGuid());
        certification.CertificationType = classification;

        var result = _service.Calculate(
            CreateRequirement(), new[] { certification },
            CreateRule(), EvaluationDate);

        Assert.Equal(VendorComplianceCalculationStatus.InsufficientData, result.Status);
        Assert.Null(result.CalculatedActualValue);
        Assert.Null(result.EffectiveActualValue);
        Assert.False(string.IsNullOrWhiteSpace(result.Message));
    }

    [Fact]
    public void Calculate_MissingCompletionDate_ReturnsInsufficientData()
    {
        var certification = CreateCertification(Guid.NewGuid());
        certification.DateCompleted = null;

        var result = _service.Calculate(
            CreateRequirement(), new[] { certification },
            CreateRule(), EvaluationDate);

        Assert.Equal(VendorComplianceCalculationStatus.InsufficientData, result.Status);
        Assert.Null(result.CalculatedActualValue);
        Assert.Null(result.EffectiveActualValue);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Calculate_MissingExpiryDate_RespectsRule(bool allowMissing)
    {
        var certification = CreateCertification(Guid.NewGuid());
        certification.ExpiryDate = null;

        var result = _service.Calculate(
            CreateRequirement(), new[] { certification },
            CreateRule(allowMissingExpiry: allowMissing), EvaluationDate);

        Assert.Equal(
            allowMissing
                ? VendorComplianceCalculationStatus.Calculated
                : VendorComplianceCalculationStatus.InsufficientData,
            result.Status);

        Assert.Equal(
            allowMissing ? (decimal?)1m : null,
            result.CalculatedActualValue);

        Assert.Equal(result.CalculatedActualValue, result.EffectiveActualValue);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Calculate_InvalidPersonIdentifier_ReturnsInsufficientData(
        bool useEmptyGuid)
    {
        var certification = CreateCertification(Guid.NewGuid());
        certification.CertificationPersonId =
            useEmptyGuid ? Guid.Empty : (Guid?)null;

        var result = _service.Calculate(
            CreateRequirement(), new[] { certification },
            CreateRule(), EvaluationDate);

        Assert.Equal(VendorComplianceCalculationStatus.InsufficientData, result.Status);
        Assert.Null(result.CalculatedActualValue);
        Assert.Null(result.EffectiveActualValue);
    }

    [Fact]
    public void Calculate_NoEligibilityRule_ReturnsRulesNotConfigured()
    {
        var requirement = CreateRequirement();

        var result = _service.Calculate(
            requirement, new[] { CreateCertification(Guid.NewGuid()) },
            null, EvaluationDate);

        Assert.Equal(VendorComplianceCalculationStatus.RulesNotConfigured, result.Status);
        Assert.Null(result.CalculatedActualValue);
        Assert.Null(result.EffectiveActualValue);
        Assert.Equal(12m, requirement.ActualValue);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Calculate_MismatchedRule_ReturnsRulesNotConfigured(
        bool wrongVendor)
    {
        var rule = new VendorComplianceEligibilityRule
        {
            VendorId = wrongVendor ? Guid.NewGuid() : VendorId,
            RequirementType = wrongVendor
                ? VendorComplianceRequirementType.CertifiedEngineers
                : VendorComplianceRequirementType.TechnicalSales,
            EligibleCertificationTypes = new[] { "Technical" }
        };

        var result = _service.Calculate(
            CreateRequirement(), new[] { CreateCertification(Guid.NewGuid()) },
            rule, EvaluationDate);

        Assert.Equal(VendorComplianceCalculationStatus.RulesNotConfigured, result.Status);
        Assert.Null(result.EffectiveActualValue);
    }

    [Fact]
    public void Calculate_EmptyEligibleTypes_ReturnsRulesNotConfigured()
    {
        var rule = new VendorComplianceEligibilityRule
        {
            VendorId = VendorId,
            RequirementType = VendorComplianceRequirementType.CertifiedEngineers,
            EligibleCertificationTypes = new[] { "", "   " }
        };

        var result = _service.Calculate(
            CreateRequirement(), new[] { CreateCertification(Guid.NewGuid()) },
            rule, EvaluationDate);

        Assert.Equal(VendorComplianceCalculationStatus.RulesNotConfigured, result.Status);
        Assert.Null(result.EffectiveActualValue);
    }

    [Fact]
    public void Calculate_ManualSource_PreservesStoredValue()
    {
        var requirement = CreateRequirement();
        requirement.ActualValueSource =
            VendorComplianceActualValueSource.Manual;

        var result = _service.Calculate(
            requirement, new[] { CreateCertification(Guid.NewGuid()) },
            CreateRule(), EvaluationDate);

        Assert.Equal(VendorComplianceCalculationStatus.Manual, result.Status);
        Assert.Null(result.CalculatedActualValue);
        Assert.Equal(12m, result.EffectiveActualValue);
        Assert.Equal(12m, requirement.ActualValue);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Calculate_InvalidReportingPeriod_ReturnsInsufficientData(
        bool reversedPeriod)
    {
        var requirement = CreateRequirement();

        if (reversedPeriod)
            requirement.PeriodEnd = requirement.PeriodStart.AddDays(-1);

        var asOfDate = reversedPeriod
            ? EvaluationDate
            : requirement.PeriodStart.AddDays(-1);

        var result = _service.Calculate(
            requirement, new[] { CreateCertification(Guid.NewGuid()) },
            CreateRule(), asOfDate);

        Assert.Equal(VendorComplianceCalculationStatus.InsufficientData, result.Status);
        Assert.Null(result.EffectiveActualValue);
    }

    [Fact]
    public void Calculate_Competencies_RemainsUnconfigured()
    {
        var requirement = CreateRequirement();
        requirement.RequirementType =
            VendorComplianceRequirementType.Competencies;

        var rule = new VendorComplianceEligibilityRule
        {
            VendorId = VendorId,
            RequirementType = VendorComplianceRequirementType.Competencies,
            EligibleCertificationTypes = new[] { "Technical" }
        };

        var result = _service.Calculate(
            requirement, new[] { CreateCertification(Guid.NewGuid()) },
            rule, EvaluationDate);

        Assert.Equal(VendorComplianceCalculationStatus.RulesNotConfigured, result.Status);
        Assert.Null(result.EffectiveActualValue);
    }
}
