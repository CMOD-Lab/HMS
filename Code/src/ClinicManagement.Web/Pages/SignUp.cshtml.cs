using ClinicManagement.Application.DTOs;
using ClinicManagement.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClinicManagement.Web.Pages;

/// <summary>Page model for login and patient signup (migrated from SignUp.aspx).</summary>
public class SignUpModel : PageModel
{
    private readonly AuthService _authService;
    private readonly ILogger<SignUpModel> _logger;

    public SignUpModel(AuthService authService, ILogger<SignUpModel> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    public string LoginMessage { get; set; } = string.Empty;
    public string LoginEmail { get; set; } = string.Empty;
    public string SignupMessage { get; set; } = string.Empty;
    public bool SignupSuccess { get; set; }

    public void OnGet()
    {
        // Clear session on page load
        HttpContext.Session.Clear();
    }

    /// <summary>Handles login form submission.</summary>
    public async Task<IActionResult> OnPostLoginAsync(
        string loginEmail,
        string loginPassword,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(loginEmail) || string.IsNullOrWhiteSpace(loginPassword))
        {
            LoginMessage = "Please enter email and password.";
            LoginEmail = loginEmail ?? string.Empty;
            return Page();
        }

        var request = new LoginRequestDto { Email = loginEmail, Password = loginPassword };
        var result = await _authService.ValidateLoginAsync(request, cancellationToken);

        if (!result.IsSuccess)
        {
            LoginMessage = result.Message;
            LoginEmail = loginEmail;
            return Page();
        }

        // Store user info in session
        HttpContext.Session.SetInt32("UserId", result.UserId);
        HttpContext.Session.SetInt32("UserType", result.UserType);
        HttpContext.Session.SetString("UserEmail", result.Email);

        // Redirect based on user type
        return result.UserType switch
        {
            1 => RedirectToPage("/Patient/PatientHome"),
            2 => RedirectToPage("/Doctor/DoctorHome"),
            3 => RedirectToPage("/Admin/AdminHome"),
            _ => RedirectToPage("/SignUp")
        };
    }

    /// <summary>Handles patient signup form submission.</summary>
    public async Task<IActionResult> OnPostSignupAsync(
        string signupName,
        string signupBirthDate,
        string signupEmail,
        string signupPassword,
        string signupPhone,
        string signupGender,
        string signupAddress,
        CancellationToken cancellationToken)
    {
        var dto = new PatientSignupDto
        {
            Name = signupName ?? string.Empty,
            BirthDate = signupBirthDate ?? string.Empty,
            Email = signupEmail ?? string.Empty,
            Password = signupPassword ?? string.Empty,
            PhoneNo = signupPhone ?? string.Empty,
            Gender = signupGender ?? "M",
            Address = signupAddress ?? string.Empty
        };

        var result = await _authService.RegisterPatientAsync(dto, cancellationToken);

        if (!result.IsSuccess)
        {
            SignupMessage = result.Message;
            SignupSuccess = false;
            return Page();
        }

        // Store user info in session and redirect
        HttpContext.Session.SetInt32("UserId", result.UserId);
        HttpContext.Session.SetInt32("UserType", result.UserType);
        HttpContext.Session.SetString("UserEmail", result.Email);

        return RedirectToPage("/Patient/PatientHome");
    }

    /// <summary>Handles logout.</summary>
    public IActionResult OnPostLogout()
    {
        HttpContext.Session.Clear();
        return RedirectToPage("/SignUp");
    }
}
