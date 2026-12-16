
using OnXPortfolio.Application.Certifications;
using OnXPortfolio.Domain.Vendors;

namespace OnXPortfolio.Tests.Certifications;

public sealed class CertificationImportVendorResolverTests
{
    private readonly Vendor _hpe = new()
    {
        Id = Guid.NewGuid(),
        Name = "HPE",
        IsActive = true
    };

    private readonly Vendor _hpeNetworking = new()
    {
        Id = Guid.NewGuid(),
        Name = "HPE Networking",
        IsActive = false
    };

    private readonly Vendor _ibmHardware = new()
    {
        Id = Guid.NewGuid(),
        Name = "IBM Hardware",
        IsActive = false
    };

    private Vendor[] Vendors =>
        new[] { _hpe, _hpeNetworking, _ibmHardware };

    [Fact]
    public void NewCertification_ActiveVendor_IsAllowed()
    {
        var result = CertificationImportVendorResolver.Resolve(
            Vendors, "HPE");

        Assert.Same(_hpe, result);
    }

    [Fact]
    public void NewCertification_InactiveVendor_IsRejected()
    {
        var result = CertificationImportVendorResolver.Resolve(
            Vendors, "HPE Networking");

        Assert.Null(result);
    }

    [Fact]
    public void ExistingCertification_SameInactiveVendor_IsAllowed()
    {
        var result = CertificationImportVendorResolver.Resolve(
            Vendors, "HPE Networking", _hpeNetworking.Id);

        Assert.Same(_hpeNetworking, result);
    }

    [Fact]
    public void ExistingCertification_SameActiveVendor_IsAllowed()
    {
        var result = CertificationImportVendorResolver.Resolve(
            Vendors, "HPE", _hpe.Id);

        Assert.Same(_hpe, result);
    }

    [Fact]
    public void ExistingCertification_ChangeToActiveVendor_IsAllowed()
    {
        var result = CertificationImportVendorResolver.Resolve(
            Vendors, "HPE", _hpeNetworking.Id);

        Assert.Same(_hpe, result);
    }

    [Fact]
    public void ExistingCertification_ChangeToInactiveVendor_IsRejected()
    {
        var result = CertificationImportVendorResolver.Resolve(
            Vendors, "IBM Hardware", _hpeNetworking.Id);

        Assert.Null(result);
    }

    [Theory]
    [InlineData("hpe")]
    [InlineData("Hpe")]
    [InlineData("  HPE  ")]
    public void VendorName_CaseAndWhitespace_AreHandled(string name)
    {
        var result = CertificationImportVendorResolver.Resolve(
            Vendors, name);

        Assert.Same(_hpe, result);
    }

    [Fact]
    public void UnknownVendor_IsRejected()
    {
        var result = CertificationImportVendorResolver.Resolve(
            Vendors, "Unknown Vendor");

        Assert.Null(result);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void MissingVendorName_IsRejected(string? name)
    {
        var result = CertificationImportVendorResolver.Resolve(
            Vendors, name);

        Assert.Null(result);
    }

    [Fact]
    public void AmbiguousActiveVendorName_IsRejected()
    {
        var duplicate = new Vendor
        {
            Id = Guid.NewGuid(),
            Name = "hpe",
            IsActive = true
        };

        var result = CertificationImportVendorResolver.Resolve(
            new[] { _hpe, duplicate }, "HPE");

        Assert.Null(result);
    }

    [Fact]
    public void AmbiguousVendorName_OriginalAssociation_IsPreserved()
    {
        var duplicate = new Vendor
        {
            Id = Guid.NewGuid(),
            Name = "hpe networking",
            IsActive = true
        };

        var result = CertificationImportVendorResolver.Resolve(
            new[] { _hpeNetworking, duplicate },
            "HPE Networking",
            _hpeNetworking.Id);

        Assert.Same(_hpeNetworking, result);
    }

    [Fact]
    public void Resolution_DoesNotReactivateInactiveVendor()
    {
        var result = CertificationImportVendorResolver.Resolve(
            Vendors, "HPE Networking", _hpeNetworking.Id);

        Assert.Same(_hpeNetworking, result);
        Assert.False(_hpeNetworking.IsActive);
    }
}
