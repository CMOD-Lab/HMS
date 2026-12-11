using ClinicManagement.Application.DTOs;
using ClinicManagement.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClinicManagement.Web.Pages.Admin;

/// <summary>Admin home dashboard page model (migrated from AdminHome.aspx).</summary>
public class AdminHomeModel : PageModel
{
    private readonly AdminService _adminService;
    private readonly ILogger<AdminHomeModel> _logger;

    public AdminHomeModel(AdminService adminService, ILogger<AdminHomeModel> logger)
    {
        _adminService = adminService;
        _logger = logger;
    }

    public AdminHomeDto AdminHome { get; set; } = new AdminHomeDto();

    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        var userType = HttpContext.Session.GetInt32("UserType");

        if (userId == null || userType != 3)
        {
            return RedirectToPage("/SignUp");
        }

        AdminHome = await _adminService.GetAdminHomeInfoAsync(cancellationToken);
        return Page();
    }
}
