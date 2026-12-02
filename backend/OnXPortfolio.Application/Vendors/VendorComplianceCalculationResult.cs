namespace OnXPortfolio.Application.Vendors;

public sealed class VendorComplianceCalculationResult
{
    public VendorComplianceCalculationStatus Status { get; init; }

    public decimal? CalculatedActualValue { get; init; }

    public decimal? EffectiveActualValue { get; init; }

    public string? Message { get; init; }
}
