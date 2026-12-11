using ClinicManagement.Application.DTOs;
using ClinicManagement.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClinicManagement.Web.Pages.Doctor;

/// <summary>Pending appointments page model (migrated from PendingAppointment.aspx).</summary>
public class PendingAppointmentModel : PageModel
{
    private readonly AppointmentService _appointmentService;
    private readonly ILogger<PendingAppointmentModel> _logger;

    public PendingAppointmentModel(AppointmentService appointmentService, ILogger<PendingAppointmentModel> logger)
    {
        _appointmentService = appointmentService;
        _logger = logger;
    }

    public IEnumerable<AppointmentDto> PendingAppointments { get; set; } = new List<AppointmentDto>();
    public string Message { get; set; } = string.Empty;
    public bool IsSuccess { get; set; }

    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        var userType = HttpContext.Session.GetInt32("UserType");

        if (userId == null || userType != 2)
        {
            return RedirectToPage("/SignUp");
        }

        PendingAppointments = await _appointmentService.GetPendingAppointmentsAsync(userId.Value, cancellationToken);
        return Page();
    }

    public async Task<IActionResult> OnPostApproveAsync(int appointmentId, CancellationToken cancellationToken)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return RedirectToPage("/SignUp");

        var success = await _appointmentService.ApproveAppointmentAsync(appointmentId, cancellationToken);
        Message = success ? "Appointment approved successfully." : "Error approving appointment.";
        IsSuccess = success;

        PendingAppointments = await _appointmentService.GetPendingAppointmentsAsync(userId.Value, cancellationToken);
        return Page();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int appointmentId, CancellationToken cancellationToken)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return RedirectToPage("/SignUp");

        var success = await _appointmentService.DeleteAppointmentAsync(appointmentId, cancellationToken);
        Message = success ? "Appointment rejected." : "Error rejecting appointment.";
        IsSuccess = success;

        PendingAppointments = await _appointmentService.GetPendingAppointmentsAsync(userId.Value, cancellationToken);
        return Page();
    }
}
