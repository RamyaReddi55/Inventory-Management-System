using System.ComponentModel.DataAnnotations;
using AssetSphere.Models;

namespace AssetSphere.ViewModels;

public class UserFormViewModel
{
    public int Id { get; set; }

    [Required, MaxLength(30), Display(Name = "Employee ID")]
    public string EmployeeId { get; set; } = string.Empty;

    [Required, MaxLength(50), Display(Name = "First Name")]
    public string FirstName { get; set; } = string.Empty;

    [Required, MaxLength(50), Display(Name = "Last Name")]
    public string LastName { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(100)]
    public string Email { get; set; } = string.Empty;

    [MaxLength(20), Display(Name = "Mobile Number")]
    public string? MobileNumber { get; set; }

    [Required, MaxLength(50)]
    public string Username { get; set; } = string.Empty;

    // Only required when creating a new user.
    [DataType(DataType.Password)]
    public string? Password { get; set; }

    [MaxLength(50)]
    public string? Department { get; set; }

    [Required, Display(Name = "Role")]
    public int RoleId { get; set; }

    public bool IsActive { get; set; } = true;
    public bool IsEditMode { get; set; }

    public List<Role> Roles { get; set; } = new();
}

public class UserListViewModel
{
    public string? Keyword { get; set; }
    public int? RoleId { get; set; }
    public bool? IsActive { get; set; }

    public List<User> Users { get; set; } = new();
    public List<Role> Roles { get; set; } = new();

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public int TotalCount { get; set; }
    public int TotalPages => PageSize == 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
}

public class ChangePasswordViewModel
{
    [Required, DataType(DataType.Password), Display(Name = "Current Password")]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required, DataType(DataType.Password), Display(Name = "New Password")]
    public string NewPassword { get; set; } = string.Empty;

    [Required, DataType(DataType.Password), Display(Name = "Confirm New Password")]
    [Compare(nameof(NewPassword), ErrorMessage = "New password and confirmation do not match.")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

public class ProfileViewModel
{
    public int Id { get; set; }

    [Required, MaxLength(50), Display(Name = "First Name")]
    public string FirstName { get; set; } = string.Empty;

    [Required, MaxLength(50), Display(Name = "Last Name")]
    public string LastName { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [MaxLength(20), Display(Name = "Mobile Number")]
    public string? MobileNumber { get; set; }

    public string Username { get; set; } = string.Empty;
    public string RoleName { get; set; } = string.Empty;
    public string EmployeeId { get; set; } = string.Empty;
    public string? Department { get; set; }
    public DateTime CreatedDate { get; set; }
}
