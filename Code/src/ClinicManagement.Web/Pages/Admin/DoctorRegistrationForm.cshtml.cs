using ClinicManagement.Application.DTOs;
using ClinicManagement.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClinicManagement.Web.Pages.Admin;

/// <summary>Doctor registration form page model (migrated from DoctorRegistrationForm.aspx).</summary>
public class DoctorRegistrationFormModel : PageModel
{
    private readonly DoctorService _doctorService;
    private readonly AdminService _adminService;
    private readonly ILogger<DoctorRegistrationFormModel> _logger;

    public DoctorRegistrationFormModel(
        DoctorService doctorService,
        AdminService adminService,
        ILogger<DoctorRegistrationFormModel> logger)
    {
        _doctorService = doctorService;
        _adminService = adminService;
        _logger = logger;
    }

    public string Message { get; set; } = string.Empty;
    public bool IsSuccess { get; set; }
    public IEnumerable<DepartmentDto> Departments { get; set; } = new List<DepartmentDto>();

    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        var userType = HttpContext.Session.GetInt32("UserType");

        if (userId == null || userType != 3)
        {
            return RedirectToPage("/SignUp");
        }

        Departments = await _adminService.GetAllDepartmentsAsync(cancellationToken);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(
        string name, string email, string password, string birthDate,
        int deptNo, string phone, string gender, string address,
        int workExperience, int monthlySalary, int chargesPerVisit,
        string specialization, string qualification,
        CancellationToken cancellationToken)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null)
        {
            return RedirectToPage("/SignUp");
        }

        Departments = await _adminService.GetAllDepartmentsAsync(cancellationToken);

        // Check if email already exists
        if (await _doctorService.DoctorEmailExistsAsync(email, cancellationToken))
        {
            Message = "This email already exists. Please choose a different one.";
            IsSuccess = false;
            return Page();
        }

        var dto = new DoctorCreateDto
        {
            Name = name,
            Email = email,
            Password = password,
            BirthDate = birthDate,
            DeptNo = deptNo,
            Phone = phone,
            Gender = gender.Length > 0 ? gender[0] : 'M',
            Address = address,
            WorkExperience = workExperience,
            MonthlySalary = monthlySalary,
            ChargesPerVisit = chargesPerVisit,
            Specialization = specialization,
            Qualification = qualification
        };

        var success = await _doctorService.AddDoctorAsync(dto, cancellationToken);

        if (success)
        {
            Message = "Doctor added successfully!";
            IsSuccess = true;
        }
        else
        {
            Message = "An error occurred while adding the doctor.";
            IsSuccess = false;
        }

        return Page();
    }
}
