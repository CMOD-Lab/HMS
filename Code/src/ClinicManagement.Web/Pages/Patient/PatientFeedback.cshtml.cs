using ClinicManagement.Application.DTOs;
using ClinicManagement.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClinicManagement.Web.Pages.Patient;

/// <summary>Patient feedback page model (migrated from PatientFeedback.aspx).</summary>
public class PatientFeedbackModel : PageModel
{
    private readonly AppointmentService _appointmentService;
    private readonly ILogger<PatientFeedbackModel> _logger;

    public PatientFeedbackModel(AppointmentService appointmentService, ILogger<PatientFeedbackModel> logger)
    {
        _appointmentService = appointmentService;
        _logger = logger;
    }

    public AppointmentDto? PendingFeedback { get; set; }
    public string Message { get; set; } = string.Empty;
    public bool IsSuccess { get; set; }

    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        var userType = HttpContext.Session.GetInt32("UserType");

        if (userId == null || userType != 1)
        {
            return RedirectToPage("/SignUp");
        }

        PendingFeedback = await _appointmentService.GetPendingFeedbackAsync(userId.Value, cancellationToken);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int appointmentId, CancellationToken cancellationToken)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return RedirectToPage("/SignUp");

        var success = await _appointmentService.StoreFeedbackAsync(appointmentId, cancellationToken);
        Message = success ? "Thank you for your feedback!" : "Error submitting feedback.";
        IsSuccess = success;

        return Page();
    }
}
