using ClinicManagement.Application.DTOs;
using ClinicManagement.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClinicManagement.Web.Pages.Patient;

/// <summary>Take appointment page model (migrated from TakeAppointment.aspx).</summary>
public class TakeAppointmentModel : PageModel
{
    private readonly AppointmentService _appointmentService;
    private readonly ILogger<TakeAppointmentModel> _logger;

    public TakeAppointmentModel(AppointmentService appointmentService, ILogger<TakeAppointmentModel> logger)
    {
        _appointmentService = appointmentService;
        _logger = logger;
    }

    public IEnumerable<AppointmentDto> FreeSlots { get; set; } = new List<AppointmentDto>();
    public int DoctorId { get; set; }

    public async Task<IActionResult> OnGetAsync(int doctorId, CancellationToken cancellationToken)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        var userType = HttpContext.Session.GetInt32("UserType");

        if (userId == null || userType != 1)
        {
            return RedirectToPage("/SignUp");
        }

        DoctorId = doctorId;
        FreeSlots = await _appointmentService.GetFreeSlotsAsync(doctorId, userId.Value, cancellationToken);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int doctorId, int slotId, CancellationToken cancellationToken)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return RedirectToPage("/SignUp");

        var dto = new AppointmentCreateDto
        {
            DoctorId = doctorId,
            PatientId = userId.Value,
            FreeSlotId = slotId
        };

        await _appointmentService.BookAppointmentAsync(dto, cancellationToken);
        return RedirectToPage("/Patient/AppointmentRequestSent");
    }
}
