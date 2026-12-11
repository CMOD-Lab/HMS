using ClinicManagement.Application.DTOs;
using ClinicManagement.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClinicManagement.Web.Pages.Admin;

/// <summary>Add staff page model (migrated from AddStaff.aspx).</summary>
public class AddStaffModel : PageModel
{
    private readonly StaffService _staffService;
    private readonly ILogger<AddStaffModel> _logger;

    public AddStaffModel(StaffService staffService, ILogger<AddStaffModel> logger)
    {
        _staffService = staffService;
        _logger = logger;
    }

    public string Message { get; set; } = string.Empty;
    public bool IsSuccess { get; set; }

    public IActionResult OnGet()
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        var userType = HttpContext.Session.GetInt32("UserType");

        if (userId == null || userType != 3)
        {
            return RedirectToPage("/SignUp");
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(
        string name, string birthDate, string phone, string gender,
        string address, int salary, string qualification, string designation,
        CancellationToken cancellationToken)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return RedirectToPage("/SignUp");

        var dto = new StaffCreateDto
        {
            Name = name,
            BirthDate = birthDate,
            Phone = phone,
            Gender = gender.Length > 0 ? gender[0] : 'M',
            Address = address,
            Salary = salary,
            Qualification = qualification,
            Designation = designation
        };

        var success = await _staffService.AddStaffAsync(dto, cancellationToken);

        Message = success ? "Staff member added successfully!" : "An error occurred while adding the staff member.";
        IsSuccess = success;

        return Page();
    }
}
