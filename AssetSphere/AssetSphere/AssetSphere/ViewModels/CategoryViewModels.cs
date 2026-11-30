using System.ComponentModel.DataAnnotations;

namespace AssetSphere.ViewModels;

public class CategoryFormViewModel
{
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(250)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;
}
