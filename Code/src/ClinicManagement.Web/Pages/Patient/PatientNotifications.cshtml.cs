using ClinicManagement.Application.DTOs;
using ClinicManagement.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClinicManagement.Web.Pages.Patient;

/// <summary>Patient notifications page model (migrated from PatientNotifications.aspx).</summary>
public class PatientNotificationsModel : PageModel
{
    private readonly AppointmentService _appointmentService;
    private readonly ILogger<PatientNotificationsModel> _logger;

    public PatientNotificationsModel(AppointmentService appointmentService, ILogger<PatientNotificationsModel> logger)
    {
        _appointmentService = appointmentService;
        _logger = logger;
    }

    public AppointmentDto? Notification { get; set; }

    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        var userType = HttpContext.Session.GetInt32("UserType");

        if (userId == null || userType != 1)
        {
            return RedirectToPage("/SignUp");
        }

        Notification = await _appointmentService.GetCurrentAppointmentAsync(userId.Value, cancellationToken);
        return Page();
    }
}
