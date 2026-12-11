using ClinicManagement.Application.DTOs;
using ClinicManagement.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClinicManagement.Web.Pages.Doctor;

/// <summary>History update page model (migrated from HistoryUpdate.aspx).</summary>
public class HistoryUpdateModel : PageModel
{
    private readonly AppointmentService _appointmentService;
    private readonly ILogger<HistoryUpdateModel> _logger;

    public HistoryUpdateModel(AppointmentService appointmentService, ILogger<HistoryUpdateModel> logger)
    {
        _appointmentService = appointmentService;
        _logger = logger;
    }

    public int AppointmentId { get; set; }
    public string Message { get; set; } = string.Empty;
    public bool IsSuccess { get; set; }

    public IActionResult OnGet(int appointmentId)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        var userType = HttpContext.Session.GetInt32("UserType");

        if (userId == null || userType != 2)
        {
            return RedirectToPage("/SignUp");
        }

        AppointmentId = appointmentId;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(
        int appointmentId, string disease, string progress, string prescription,
        CancellationToken cancellationToken)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return RedirectToPage("/SignUp");

        AppointmentId = appointmentId;

        var dto = new PrescriptionUpdateDto
        {
            DoctorId = userId.Value,
            AppointmentId = appointmentId,
            Disease = disease ?? string.Empty,
            Progress = progress ?? string.Empty,
            Prescription = prescription ?? string.Empty
        };

        var success = await _appointmentService.UpdatePrescriptionAsync(dto, cancellationToken);
        Message = success ? "History updated successfully!" : "Error updating history.";
        IsSuccess = success;

        return Page();
    }
}
