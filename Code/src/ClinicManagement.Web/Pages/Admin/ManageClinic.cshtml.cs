using ClinicManagement.Application.DTOs;
using ClinicManagement.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClinicManagement.Web.Pages.Admin;

/// <summary>Manage clinic page model (migrated from ManageClinic.aspx).</summary>
public class ManageClinicModel : PageModel
{
    private readonly DoctorService _doctorService;
    private readonly PatientService _patientService;
    private readonly StaffService _staffService;
    private readonly ILogger<ManageClinicModel> _logger;

    public ManageClinicModel(
        DoctorService doctorService,
        PatientService patientService,
        StaffService staffService,
        ILogger<ManageClinicModel> logger)
    {
        _doctorService = doctorService;
        _patientService = patientService;
        _staffService = staffService;
        _logger = logger;
    }

    public IEnumerable<DoctorListDto> Doctors { get; set; } = new List<DoctorListDto>();
    public IEnumerable<PatientListDto> Patients { get; set; } = new List<PatientListDto>();
    public IEnumerable<StaffListDto> Staff { get; set; } = new List<StaffListDto>();
    public string DoctorSearch { get; set; } = string.Empty;
    public string PatientSearch { get; set; } = string.Empty;
    public string StaffSearch { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public bool IsSuccess { get; set; }

    public async Task<IActionResult> OnGetAsync(
        string? doctorSearch, string? patientSearch, string? staffSearch,
        CancellationToken cancellationToken)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        var userType = HttpContext.Session.GetInt32("UserType");

        if (userId == null || userType != 3)
        {
            return RedirectToPage("/SignUp");
        }

        DoctorSearch = doctorSearch ?? string.Empty;
        PatientSearch = patientSearch ?? string.Empty;
        StaffSearch = staffSearch ?? string.Empty;

        Doctors = string.IsNullOrEmpty(DoctorSearch)
            ? await _doctorService.GetAllActiveDoctorsAsync(cancellationToken)
            : await _doctorService.SearchDoctorsAsync(DoctorSearch, cancellationToken);

        Patients = string.IsNullOrEmpty(PatientSearch)
            ? await _patientService.GetAllPatientsAsync(cancellationToken)
            : await _patientService.SearchPatientsAsync(PatientSearch, cancellationToken);

        Staff = string.IsNullOrEmpty(StaffSearch)
            ? await _staffService.GetAllStaffAsync(cancellationToken)
            : await _staffService.SearchStaffAsync(StaffSearch, cancellationToken);

        return Page();
    }

    public async Task<IActionResult> OnPostDeleteDoctorAsync(int doctorId, CancellationToken cancellationToken)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return RedirectToPage("/SignUp");

        var success = await _doctorService.DeleteDoctorAsync(doctorId, cancellationToken);
        Message = success ? "Doctor removed successfully." : "Error removing doctor.";
        IsSuccess = success;

        return await OnGetAsync(null, null, null, cancellationToken);
    }

    public async Task<IActionResult> OnPostDeleteStaffAsync(int staffId, CancellationToken cancellationToken)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return RedirectToPage("/SignUp");

        var success = await _staffService.DeleteStaffAsync(staffId, cancellationToken);
        Message = success ? "Staff member deleted successfully." : "Error deleting staff member.";
        IsSuccess = success;

        return await OnGetAsync(null, null, null, cancellationToken);
    }
}
