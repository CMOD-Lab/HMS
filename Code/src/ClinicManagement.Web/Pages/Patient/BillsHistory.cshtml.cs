using ClinicManagement.Application.DTOs;
using ClinicManagement.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClinicManagement.Web.Pages.Patient;

/// <summary>Bills history page model (migrated from BillsHistory.aspx).</summary>
public class BillsHistoryModel : PageModel
{
    private readonly AppointmentService _appointmentService;
    private readonly ILogger<BillsHistoryModel> _logger;

    public BillsHistoryModel(AppointmentService appointmentService, ILogger<BillsHistoryModel> logger)
    {
        _appointmentService = appointmentService;
        _logger = logger;
    }

    public IEnumerable<AppointmentDto> Bills { get; set; } = new List<AppointmentDto>();

    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        var userType = HttpContext.Session.GetInt32("UserType");

        if (userId == null || userType != 1)
        {
            return RedirectToPage("/SignUp");
        }

        Bills = await _appointmentService.GetBillHistoryAsync(userId.Value, cancellationToken);
        return Page();
    }
}
