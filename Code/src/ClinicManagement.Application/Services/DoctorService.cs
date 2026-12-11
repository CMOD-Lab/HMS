using AutoMapper;
using ClinicManagement.Application.DTOs;
using ClinicManagement.Domain.Entities;
using ClinicManagement.Domain.Enums;
using ClinicManagement.Domain.Interfaces.Repositories;
using Microsoft.Extensions.Logging;

namespace ClinicManagement.Application.Services;

/// <summary>Service for doctor-related operations.</summary>
public class DoctorService
{
    private readonly IDoctorRepository _doctorRepository;
    private readonly ILoginRepository _loginRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<DoctorService> _logger;

    public DoctorService(
        IDoctorRepository doctorRepository,
        ILoginRepository loginRepository,
        IMapper mapper,
        ILogger<DoctorService> logger)
    {
        _doctorRepository = doctorRepository;
        _loginRepository = loginRepository;
        _mapper = mapper;
        _logger = logger;
    }

    /// <summary>Gets all active doctors.</summary>
    public async Task<IEnumerable<DoctorListDto>> GetAllActiveDoctorsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var doctors = await _doctorRepository.GetAllActiveAsync(cancellationToken);
            return _mapper.Map<IEnumerable<DoctorListDto>>(doctors);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all active doctors");
            return Enumerable.Empty<DoctorListDto>();
        }
    }

    /// <summary>Searches doctors by name.</summary>
    public async Task<IEnumerable<DoctorListDto>> SearchDoctorsAsync(string searchQuery, CancellationToken cancellationToken = default)
    {
        try
        {
            var doctors = await _doctorRepository.SearchAsync(searchQuery, cancellationToken);
            return _mapper.Map<IEnumerable<DoctorListDto>>(doctors);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching doctors with query: {Query}", searchQuery);
            return Enumerable.Empty<DoctorListDto>();
        }
    }

    /// <summary>Gets doctor profile by ID.</summary>
    public async Task<DoctorDto?> GetDoctorProfileAsync(int doctorId, CancellationToken cancellationToken = default)
    {
        try
        {
            var doctor = await _doctorRepository.GetByIdAsync(doctorId, cancellationToken);
            return doctor == null ? null : _mapper.Map<DoctorDto>(doctor);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving doctor profile for ID: {DoctorId}", doctorId);
            return null;
        }
    }

    /// <summary>Gets doctors by department.</summary>
    public async Task<IEnumerable<DoctorListDto>> GetDoctorsByDepartmentAsync(string departmentName, CancellationToken cancellationToken = default)
    {
        try
        {
            var doctors = await _doctorRepository.GetByDepartmentAsync(departmentName, cancellationToken);
            return _mapper.Map<IEnumerable<DoctorListDto>>(doctors);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving doctors for department: {Department}", departmentName);
            return Enumerable.Empty<DoctorListDto>();
        }
    }

    /// <summary>Checks if a doctor email already exists.</summary>
    public async Task<bool> DoctorEmailExistsAsync(string email, CancellationToken cancellationToken = default)
    {
        try
        {
            return await _doctorRepository.EmailExistsAsync(email, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking doctor email: {Email}", email);
            return false;
        }
    }

    /// <summary>Adds a new doctor to the system.</summary>
    public async Task<bool> AddDoctorAsync(DoctorCreateDto dto, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Adding new doctor: {Name}", dto.Name);

            var login = new LoginTable
            {
                Email = dto.Email,
                Password = dto.Password,
                Type = UserType.Doctor
            };
            var createdLogin = await _loginRepository.AddAsync(login, cancellationToken);

            var doctor = new Doctor
            {
                DoctorId = createdLogin.LoginId,
                Name = dto.Name,
                Phone = dto.Phone,
                Address = dto.Address,
                BirthDate = DateTime.Parse(dto.BirthDate),
                DeptNo = dto.DeptNo,
                Gender = dto.Gender,
                WorkExperience = dto.WorkExperience,
                MonthlySalary = dto.MonthlySalary,
                ChargesPerVisit = dto.ChargesPerVisit,
                Specialization = dto.Specialization,
                Qualification = dto.Qualification,
                Status = 1
            };

            await _doctorRepository.AddAsync(doctor, cancellationToken);
            _logger.LogInformation("Doctor added successfully with ID: {DoctorId}", createdLogin.LoginId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding doctor: {Name}", dto.Name);
            return false;
        }
    }

    /// <summary>Soft-deletes a doctor (sets status to 0).</summary>
    public async Task<bool> DeleteDoctorAsync(int doctorId, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Soft-deleting doctor with ID: {DoctorId}", doctorId);
            return await _doctorRepository.SoftDeleteAsync(doctorId, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting doctor with ID: {DoctorId}", doctorId);
            return false;
        }
    }
}
