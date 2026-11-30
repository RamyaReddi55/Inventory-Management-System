using System.ComponentModel.DataAnnotations;

namespace AssetSphere.ViewModels;

public class OrganisationFormViewModel
{
    public int Id { get; set; }

    [Required, MaxLength(100), Display(Name = "Organisation Name")]
    public string OrganisationName { get; set; } = string.Empty;

    [MaxLength(30), Display(Name = "Organisation Code")]
    public string? OrganisationCode { get; set; }

    [MaxLength(200)]
    public string? Address { get; set; }

    [MaxLength(50)]
    public string? City { get; set; }

    [MaxLength(50)]
    public string? State { get; set; }

    [MaxLength(50)]
    public string? Country { get; set; }

    [MaxLength(20), Display(Name = "Postal Code")]
    public string? PostalCode { get; set; }

    [MaxLength(20)]
    public string? Phone { get; set; }

    [EmailAddress, MaxLength(100)]
    public string? Email { get; set; }

    [MaxLength(100), Url]
    public string? Website { get; set; }

    public string? LogoPath { get; set; }
    public IFormFile? LogoFile { get; set; }
}
