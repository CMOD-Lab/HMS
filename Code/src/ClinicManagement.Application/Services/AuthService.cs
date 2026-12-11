using AutoMapper;
using ClinicManagement.Application.DTOs;
using ClinicManagement.Domain.Entities;
using ClinicManagement.Domain.Enums;
using ClinicManagement.Domain.Interfaces.Repositories;
using Microsoft.Extensions.Logging;

namespace ClinicManagement.Application.Services;

/// <summary>Service for authentication operations.</summary>
public class AuthService
{
    private readonly ILoginRepository _loginRepository;
    private readonly IPatientRepository _patientRepository;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        ILoginRepository loginRepository,
        IPatientRepository patientRepository,
        ILogger<AuthService> logger)
    {
        _loginRepository = loginRepository;
        _patientRepository = patientRepository;
        _logger = logger;
    }

    /// <summary>Validates user login credentials.</summary>
    public async Task<LoginResponseDto> ValidateLoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Login attempt for email: {Email}", request.Email);
            var login = await _loginRepository.ValidateLoginAsync(request.Email, request.Password, cancellationToken);

            if (login == null)
            {
                return new LoginResponseDto { IsSuccess = false, Message = "Invalid email or password." };
            }

            _logger.LogInformation("Login successful for user ID: {UserId}", login.LoginId);
            return new LoginResponseDto
            {
                IsSuccess = true,
                UserId = login.LoginId,
                UserType = (int)login.Type,
                Email = login.Email,
                Message = "Login successful."
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during login for email: {Email}", request.Email);
            return new LoginResponseDto { IsSuccess = false, Message = "An error occurred during login." };
        }
    }

    /// <summary>Registers a new patient.</summary>
    public async Task<LoginResponseDto> RegisterPatientAsync(PatientSignupDto dto, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Patient registration attempt for email: {Email}", dto.Email);

            var emailExists = await _loginRepository.EmailExistsAsync(dto.Email, cancellationToken);
            if (emailExists)
            {
                return new LoginResponseDto { IsSuccess = false, Message = "Email already exists. Please choose a different one." };
            }

            var login = new LoginTable
            {
                Email = dto.Email,
                Password = dto.Password,
                Type = UserType.Patient
            };

            var createdLogin = await _loginRepository.AddAsync(login, cancellationToken);

            var patient = new Patient
            {
                PatientId = createdLogin.LoginId,
                Name = dto.Name,
                Phone = dto.PhoneNo,
                Address = dto.Address,
                BirthDate = DateTime.Parse(dto.BirthDate),
                Gender = dto.Gender.Length > 0 ? dto.Gender[0] : 'M'
            };

            await _patientRepository.AddAsync(patient, cancellationToken);

            _logger.LogInformation("Patient registered successfully with ID: {PatientId}", createdLogin.LoginId);
            return new LoginResponseDto
            {
                IsSuccess = true,
                UserId = createdLogin.LoginId,
                UserType = (int)UserType.Patient,
                Email = dto.Email,
                Message = "Registration successful."
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during patient registration for email: {Email}", dto.Email);
            return new LoginResponseDto { IsSuccess = false, Message = "An error occurred during registration." };
        }
    }
}
