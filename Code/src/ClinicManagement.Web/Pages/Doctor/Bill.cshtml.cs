using ClinicManagement.Application.DTOs;
using ClinicManagement.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClinicManagement.Web.Pages.Doctor;

/// <summary>Bill generation page model (migrated from Bill.aspx).</summary>
public class BillModel : PageModel
{
    private readonly AppointmentService _appointmentService;
    private readonly ILogger<BillModel> _logger;

    public BillModel(AppointmentService appointmentService, ILogger<BillModel> logger)
    {
        _appointmentService = appointmentService;
        _logger = logger;
    }

    public IEnumerable<AppointmentDto> TodaysAppointments { get; set; } = new List<AppointmentDto>();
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

        TodaysAppointments = await _appointmentService.GetTodaysAppointmentsAsync(userId.Value, cancellationToken);
        return Page();
    }

    public async Task<IActionResult> OnPostPaidAsync(int appointmentId, CancellationToken cancellationToken)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return RedirectToPage("/SignUp");

        var success = await _appointmentService.MarkAsPaidAsync(userId.Value, appointmentId, cancellationToken);
        Message = success ? "Appointment marked as paid." : "Error updating bill status.";
        IsSuccess = success;

        TodaysAppointments = await _appointmentService.GetTodaysAppointmentsAsync(userId.Value, cancellationToken);
        return Page();
    }

    public async Task<IActionResult> OnPostUnpaidAsync(int appointmentId, CancellationToken cancellationToken)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return RedirectToPage("/SignUp");

        var success = await _appointmentService.MarkAsUnpaidAsync(userId.Value, appointmentId, cancellationToken);
        Message = success ? "Appointment marked as unpaid." : "Error updating bill status.";
        IsSuccess = success;

        TodaysAppointments = await _appointmentService.GetTodaysAppointmentsAsync(userId.Value, cancellationToken);
        return Page();
    }
}
