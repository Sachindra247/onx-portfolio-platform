using System.ComponentModel.DataAnnotations;
using OnXPortfolio.Domain.Certifications;

namespace OnXPortfolio.Application.Certifications;

public sealed class UpdateCertificationRequest
{
    public Guid? CertificationPersonId
    {
        get;
        set;
    }

    public Guid? PersonApplicationUserId
    {
        get;
        set;
    }

    [Required]
    [StringLength(200)]
    public string PersonName { get; set; } =
        string.Empty;

    [EmailAddress]
    [StringLength(320)]
    public string? PersonEmail { get; set; }

    public Guid? ManagerCertificationPersonId
    {
        get;
        set;
    }

    public Guid? ManagerApplicationUserId
    {
        get;
        set;
    }

    [StringLength(200)]
    public string? ManagerName { get; set; }

    [EmailAddress]
    [StringLength(320)]
    public string? ManagerEmail { get; set; }

    [Required]
    [StringLength(400)]
    public string CertificationName { get; set; } =
        string.Empty;

    [Required]
    public CertificationStatus Status { get; set; }

    public DateOnly? AssignedDate { get; set; }

    public DateOnly? DateCompleted { get; set; }

    public DateOnly? ExpiryDate { get; set; }

    [StringLength(300)]
    public string? PracticeLead { get; set; }

    [StringLength(500)]
    public string? RebateImpact { get; set; }

    [StringLength(3000)]
    public string? Notes { get; set; }

    [Required]
    public Guid VendorId { get; set; }

    [MaxLength(300)]
    public string? Program { get; set; }

    [MaxLength(100)]
    public string? Category { get; set; }

    private string? _certificationType;

    [System.Text.Json.Serialization.JsonIgnore]
    public bool CertificationTypeSpecified { get; private set; }

    [MaxLength(100)]
    public string? CertificationType
    {
        get => _certificationType;
        set
        {
            _certificationType = value;
            CertificationTypeSpecified = true;
        }
    }

    [MaxLength(100)]
    public string? Fee { get; set; }

    [MaxLength(100)]
    public string? Location { get; set; }

}