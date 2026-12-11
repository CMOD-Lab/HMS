using ClinicManagement.Application.DTOs;
using ClinicManagement.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClinicManagement.Web.Pages.Patient;

/// <summary>Treatment history page model (migrated from TreatmentHistory.aspx).</summary>
public class TreatmentHistoryModel : PageModel
{
    private readonly AppointmentService _appointmentService;
    private readonly ILogger<TreatmentHistoryModel> _logger;

    public TreatmentHistoryModel(AppointmentService appointmentService, ILogger<TreatmentHistoryModel> logger)
    {
        _appointmentService = appointmentService;
        _logger = logger;
    }

    public IEnumerable<AppointmentDto> Treatments { get; set; } = new List<AppointmentDto>();

    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        var userType = HttpContext.Session.GetInt32("UserType");

        if (userId == null || userType != 1)
        {
            return RedirectToPage("/SignUp");
        }

        Treatments = await _appointmentService.GetTreatmentHistoryAsync(userId.Value, cancellationToken);
        return Page();
    }
}
