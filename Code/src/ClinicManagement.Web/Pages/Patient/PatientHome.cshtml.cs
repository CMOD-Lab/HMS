using ClinicManagement.Application.DTOs;
using ClinicManagement.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClinicManagement.Web.Pages.Patient;

/// <summary>Patient home page model (migrated from PatientHome.aspx).</summary>
public class PatientHomeModel : PageModel
{
    private readonly PatientService _patientService;
    private readonly ILogger<PatientHomeModel> _logger;

    public PatientHomeModel(PatientService patientService, ILogger<PatientHomeModel> logger)
    {
        _patientService = patientService;
        _logger = logger;
    }

    public PatientDto? Patient { get; set; }

    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        var userType = HttpContext.Session.GetInt32("UserType");

        if (userId == null || userType != 1)
        {
            return RedirectToPage("/SignUp");
        }

        Patient = await _patientService.GetPatientInfoAsync(userId.Value, cancellationToken);
        return Page();
    }
}
