using AssetSphere.Authorization;
using AssetSphere.Models;
using AssetSphere.Services.Interfaces;
using AssetSphere.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace AssetSphere.Controllers;

[HasPermission(Permissions.ViewReport)]
public class ReportsController : BaseController
{
    private readonly IReportService _reportService;
    private readonly ICategoryService _categoryService;
    private readonly IUserService _userService;
    private readonly IOrganisationService _organisationService;

    public ReportsController(IReportService reportService, ICategoryService categoryService,
        IUserService userService, IOrganisationService organisationService)
    {
        _reportService = reportService;
        _categoryService = categoryService;
        _userService = userService;
        _organisationService = organisationService;
    }

    public IActionResult Index() => View();

    private async Task<ReportFilter> BuildFilter(DateTime? from, DateTime? to, int? categoryId,
        AssetStatus? status, string? location, string? department, int? assignedToUserId) =>
        await Task.FromResult(new ReportFilter
        {
            FromDate = from,
            ToDate = to,
            CategoryId = categoryId,
            Status = status,
            Location = location,
            Department = department,
            AssignedToUserId = assignedToUserId
        });

    private async Task<ReportViewModel> BaseViewModel(string name, ReportFilter filter)
    {
        var org = await _organisationService.GetAsync();
        return new ReportViewModel
        {
            ReportName = name,
            OrganisationName = org?.OrganisationName ?? "AssetSphere",
            GeneratedDate = DateTime.Now,
            FromDate = filter.FromDate,
            ToDate = filter.ToDate,
            CategoryId = filter.CategoryId,
            Status = filter.Status,
            Location = filter.Location,
            Department = filter.Department,
            AssignedToUserId = filter.AssignedToUserId,
            Categories = await _categoryService.GetAllAsync(),
            Users = (await _userService.SearchAsync(new UserSearchFilter { PageSize = 1000 })).Items
        };
    }

    public async Task<IActionResult> InventoryRegister(DateTime? from, DateTime? to, int? categoryId,
        AssetStatus? status, string? location, string? department, int? assignedToUserId)
    {
        var filter = await BuildFilter(from, to, categoryId, status, location, department, assignedToUserId);
        var vm = await BaseViewModel("Inventory Register", filter);
        vm.InventoryRegister = await _reportService.GetInventoryRegisterAsync(filter);
        vm.TotalRecords = vm.InventoryRegister.Count;
        return View(vm);
    }

    public async Task<IActionResult> AssetStatus(DateTime? from, DateTime? to, int? categoryId,
        string? location, string? department, int? assignedToUserId)
    {
        var filter = await BuildFilter(from, to, categoryId, null, location, department, assignedToUserId);
        var vm = await BaseViewModel("Asset Status Report", filter);
        vm.StatusBreakdown = await _reportService.GetAssetStatusReportAsync(filter);
        vm.TotalRecords = vm.StatusBreakdown.Values.Sum();
        return View(vm);
    }

    public async Task<IActionResult> Category(DateTime? from, DateTime? to, AssetStatus? status,
        string? location, string? department, int? assignedToUserId)
    {
        var filter = await BuildFilter(from, to, null, status, location, department, assignedToUserId);
        var vm = await BaseViewModel("Category Report", filter);
        vm.GroupedBreakdown = await _reportService.GetCategoryReportAsync(filter);
        vm.TotalRecords = vm.GroupedBreakdown.Values.Sum();
        return View("GroupedReport", vm);
    }

    public async Task<IActionResult> Location(DateTime? from, DateTime? to, int? categoryId,
        AssetStatus? status, string? department, int? assignedToUserId)
    {
        var filter = await BuildFilter(from, to, categoryId, status, null, department, assignedToUserId);
        var vm = await BaseViewModel("Location Report", filter);
        vm.GroupedBreakdown = await _reportService.GetLocationReportAsync(filter);
        vm.TotalRecords = vm.GroupedBreakdown.Values.Sum();
        return View("GroupedReport", vm);
    }

    public async Task<IActionResult> Department(DateTime? from, DateTime? to, int? categoryId,
        AssetStatus? status, string? location, int? assignedToUserId)
    {
        var filter = await BuildFilter(from, to, categoryId, status, location, null, assignedToUserId);
        var vm = await BaseViewModel("Department / User Report", filter);
        vm.GroupedBreakdown = await _reportService.GetDepartmentReportAsync(filter);
        vm.TotalRecords = vm.GroupedBreakdown.Values.Sum();
        return View("GroupedReport", vm);
    }

    public async Task<IActionResult> Activity(DateTime? from, DateTime? to)
    {
        var filter = await BuildFilter(from, to, null, null, null, null, null);
        var vm = await BaseViewModel("Inventory Activity Report", filter);
        vm.ActivityLog = await _reportService.GetActivityReportAsync(filter);
        vm.TotalRecords = vm.ActivityLog.Count;
        return View(vm);
    }
}
