using System.ComponentModel.DataAnnotations;
using AssetSphere.Models;

namespace AssetSphere.ViewModels;

public class AssetFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Asset Code is required."), MaxLength(30)]
    [Display(Name = "Asset Code")]
    public string AssetCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Asset Name is required."), MaxLength(100)]
    [Display(Name = "Asset Name")]
    public string AssetName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Category is required.")]
    [Display(Name = "Category")]
    public int CategoryId { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    [MaxLength(100), Display(Name = "Serial Number")]
    public string? SerialNumber { get; set; }

    [Display(Name = "Purchase Date")]
    [DataType(DataType.Date)]
    public DateTime? PurchaseDate { get; set; }

    [Display(Name = "Purchase Cost")]
    [Range(0, double.MaxValue, ErrorMessage = "Purchase cost must be a positive number.")]
    public decimal? PurchaseCost { get; set; }

    [MaxLength(100)]
    public string? Location { get; set; }

    [MaxLength(50)]
    public string? Department { get; set; }

    [Display(Name = "Assigned To")]
    public int? AssignedToUserId { get; set; }

    [Required(ErrorMessage = "Status is required.")]
    public AssetStatus Status { get; set; } = AssetStatus.Available;

    public List<Category> Categories { get; set; } = new();
    public List<User> AssignableUsers { get; set; } = new();
}

public class AssetListViewModel
{
    public string? Keyword { get; set; }
    public int? CategoryId { get; set; }
    public AssetStatus? Status { get; set; }
    public string? Location { get; set; }
    public string? Department { get; set; }

    public List<Asset> Assets { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
    public List<string> Locations { get; set; } = new();
    public List<string> Departments { get; set; } = new();

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public int TotalCount { get; set; }
    public int TotalPages => PageSize == 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
}
