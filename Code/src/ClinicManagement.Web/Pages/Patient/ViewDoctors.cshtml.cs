using ClinicManagement.Application.DTOs;
using ClinicManagement.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClinicManagement.Web.Pages.Patient;

/// <summary>View doctors page model (migrated from ViewDoctors.aspx).</summary>
public class ViewDoctorsModel : PageModel
{
    private readonly DoctorService _doctorService;
    private readonly AdminService _adminService;
    private readonly ILogger<ViewDoctorsModel> _logger;

    public ViewDoctorsModel(DoctorService doctorService, AdminService adminService, ILogger<ViewDoctorsModel> logger)
    {
        _doctorService = doctorService;
        _adminService = adminService;
        _logger = logger;
    }

    public IEnumerable<DoctorListDto> Doctors { get; set; } = new List<DoctorListDto>();
    public IEnumerable<DepartmentDto> Departments { get; set; } = new List<DepartmentDto>();
    public string SelectedDepartment { get; set; } = string.Empty;

    public async Task<IActionResult> OnGetAsync(string? department, CancellationToken cancellationToken)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        var userType = HttpContext.Session.GetInt32("UserType");

        if (userId == null || userType != 1)
        {
            return RedirectToPage("/SignUp");
        }

        Departments = await _adminService.GetAllDepartmentsAsync(cancellationToken);
        SelectedDepartment = department ?? string.Empty;

        Doctors = string.IsNullOrEmpty(SelectedDepartment)
            ? await _doctorService.GetAllActiveDoctorsAsync(cancellationToken)
            : await _doctorService.GetDoctorsByDepartmentAsync(SelectedDepartment, cancellationToken);

        return Page();
    }
}
