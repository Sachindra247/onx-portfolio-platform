
using OnXPortfolio.Domain.Vendors;

namespace OnXPortfolio.Application.Certifications;

public static class CertificationImportVendorResolver
{
    public static Vendor? Resolve(
        IEnumerable<Vendor> vendors,
        string? vendorName,
        Guid? existingVendorId = null)
    {
        ArgumentNullException.ThrowIfNull(vendors);

        if (string.IsNullOrWhiteSpace(vendorName))
        {
            return null;
        }

        var matchingVendors = vendors
            .Where(vendor =>
                string.Equals(
                    vendor.Name,
                    vendorName.Trim(),
                    StringComparison.OrdinalIgnoreCase))
            .ToList();

        // Preserve an existing vendor association,
        // even when that vendor is inactive.
        if (existingVendorId.HasValue)
        {
            var existingVendor = matchingVendors
                .FirstOrDefault(vendor =>
                    vendor.Id == existingVendorId.Value);

            if (existingVendor is not null)
            {
                return existingVendor;
            }
        }

        // New vendor assignments must be active.
        var activeMatches = matchingVendors
            .Where(vendor => vendor.IsActive)
            .ToList();

        // Reject missing or ambiguous vendor matches.
        return activeMatches.Count == 1
            ? activeMatches[0]
            : null;
    }
}
