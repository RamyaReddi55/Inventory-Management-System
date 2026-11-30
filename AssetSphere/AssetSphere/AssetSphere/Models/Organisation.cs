using System.ComponentModel.DataAnnotations;

namespace AssetSphere.Models;

public class Organisation
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string OrganisationName { get; set; } = string.Empty;

    [MaxLength(30)]
    public string? OrganisationCode { get; set; }

    [MaxLength(200)]
    public string? Address { get; set; }

    [MaxLength(50)]
    public string? City { get; set; }

    [MaxLength(50)]
    public string? State { get; set; }

    [MaxLength(50)]
    public string? Country { get; set; }

    [MaxLength(20)]
    public string? PostalCode { get; set; }

    [MaxLength(20)]
    public string? Phone { get; set; }

    [MaxLength(100)]
    public string? Email { get; set; }

    [MaxLength(100)]
    public string? Website { get; set; }

    [MaxLength(250)]
    public string? LogoPath { get; set; }

    [MaxLength(50)]
    public string? UpdatedBy { get; set; }
    public DateTime? UpdatedDate { get; set; }
}
