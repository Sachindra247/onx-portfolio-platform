using OnXPortfolio.Application.Vendors;
using OnXPortfolio.Domain.Vendors;

namespace OnXPortfolio.Tests.Vendors;

public sealed class VendorComplianceCalculationServiceTests
{
    private readonly VendorComplianceCalculationService _service = new();

    [Theory]
    [InlineData(12)]
    [InlineData(0)]
    [InlineData(null)]
    public void Calculate_ManualSource_PreservesActualValue(int? actual)
    {
        var requirement = new VendorComplianceRequirement
        {
            ActualValueSource = VendorComplianceActualValueSource.Manual,
            ActualValue = actual
        };

        var result = _service.Calculate(requirement);

        Assert.Equal(VendorComplianceCalculationStatus.Manual, result.Status);
        Assert.Null(result.CalculatedActualValue);
        Assert.Equal((decimal?)actual, result.EffectiveActualValue);
        Assert.Equal((decimal?)actual, requirement.ActualValue);
        Assert.Null(result.Message);
    }

    [Theory]
    [InlineData(VendorComplianceRequirementType.CertifiedEngineers)]
    [InlineData(VendorComplianceRequirementType.TechnicalSales)]
    [InlineData(VendorComplianceRequirementType.Competencies)]
    public void Calculate_AutomaticSource_ReturnsRulesNotConfigured(
        VendorComplianceRequirementType type)
    {
        var requirement = new VendorComplianceRequirement
        {
            RequirementType = type,
            ActualValueSource = VendorComplianceActualValueSource.CertificationTracker,
            ActualValue = 12m
        };

        var result = _service.Calculate(requirement);

        Assert.Equal(VendorComplianceCalculationStatus.RulesNotConfigured, result.Status);
        Assert.Null(result.CalculatedActualValue);
        Assert.Null(result.EffectiveActualValue);
        Assert.Equal(12m, requirement.ActualValue);
        Assert.False(string.IsNullOrWhiteSpace(result.Message));
    }

    [Theory]
    [InlineData(VendorComplianceRequirementType.Sales)]
    [InlineData(VendorComplianceRequirementType.Bootcamp)]
    [InlineData(VendorComplianceRequirementType.Other)]
    public void Calculate_UnsupportedRequirement_ReturnsUnavailable(
        VendorComplianceRequirementType type)
    {
        var requirement = new VendorComplianceRequirement
        {
            RequirementType = type,
            ActualValueSource = VendorComplianceActualValueSource.CertificationTracker,
            ActualValue = 12m
        };

        var result = _service.Calculate(requirement);

        Assert.Equal(VendorComplianceCalculationStatus.UnsupportedRequirement, result.Status);
        Assert.Null(result.CalculatedActualValue);
        Assert.Null(result.EffectiveActualValue);
        Assert.Equal(12m, requirement.ActualValue);
        Assert.False(string.IsNullOrWhiteSpace(result.Message));
    }

    [Fact]
    public void Calculate_UnknownSource_ReturnsUnavailable()
    {
        var requirement = new VendorComplianceRequirement
        {
            ActualValueSource = (VendorComplianceActualValueSource)999,
            ActualValue = 12m
        };

        var result = _service.Calculate(requirement);

        Assert.Equal(VendorComplianceCalculationStatus.UnsupportedRequirement, result.Status);
        Assert.Null(result.CalculatedActualValue);
        Assert.Null(result.EffectiveActualValue);
        Assert.Equal(12m, requirement.ActualValue);
        Assert.False(string.IsNullOrWhiteSpace(result.Message));
    }

    [Fact]
    public void Calculate_NullRequirement_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(
            () => _service.Calculate(null!));
    }
}
