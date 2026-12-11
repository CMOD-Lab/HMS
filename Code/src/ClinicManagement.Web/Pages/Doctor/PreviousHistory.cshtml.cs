using ClinicManagement.Application.DTOs;
using ClinicManagement.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClinicManagement.Web.Pages.Doctor;

/// <summary>Previous history page model (migrated from PreviousHistory.aspx).</summary>
public class PreviousHistoryModel : PageModel
{
    private readonly AppointmentService _appointmentService;
    private readonly ILogger<PreviousHistoryModel> _logger;

    public PreviousHistoryModel(AppointmentService appointmentService, ILogger<PreviousHistoryModel> logger)
    {
        _appointmentService = appointmentService;
        _logger = logger;
    }

    public IEnumerable<AppointmentDto> History { get; set; } = new List<AppointmentDto>();

    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        var userType = HttpContext.Session.GetInt32("UserType");

        if (userId == null || userType != 2)
        {
            return RedirectToPage("/SignUp");
        }

        History = await _appointmentService.GetDoctorHistoryAsync(userId.Value, cancellationToken);
        return Page();
    }
}
