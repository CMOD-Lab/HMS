using AutoMapper;
using ClinicManagement.Application.DTOs;
using ClinicManagement.Domain.Interfaces.Repositories;
using Microsoft.Extensions.Logging;

namespace ClinicManagement.Application.Services;

/// <summary>Service for admin-related operations.</summary>
public class AdminService
{
    private readonly IDoctorRepository _doctorRepository;
    private readonly IPatientRepository _patientRepository;
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly IDepartmentRepository _departmentRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<AdminService> _logger;

    public AdminService(
        IDoctorRepository doctorRepository,
        IPatientRepository patientRepository,
        IAppointmentRepository appointmentRepository,
        IDepartmentRepository departmentRepository,
        IMapper mapper,
        ILogger<AdminService> logger)
    {
        _doctorRepository = doctorRepository;
        _patientRepository = patientRepository;
        _appointmentRepository = appointmentRepository;
        _departmentRepository = departmentRepository;
        _mapper = mapper;
        _logger = logger;
    }

    /// <summary>Gets admin home statistics.</summary>
    public async Task<AdminHomeDto> GetAdminHomeInfoAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var doctors = await _doctorRepository.GetAllActiveAsync(cancellationToken);
            var patients = await _patientRepository.GetAllAsync(cancellationToken);
            var departments = await _departmentRepository.GetAllAsync(cancellationToken);

            var deptStats = departments.Select(d => new DepartmentStatsDto
            {
                DeptName = d.DeptName,
                DoctorCount = doctors.Count(doc => doc.DeptNo == d.DeptNo),
                PatientCount = 0
            }).ToList();

            return new AdminHomeDto
            {
                TotalDoctors = doctors.Count(),
                TotalPatients = patients.Count(),
                TotalIncome = 0,
                DepartmentStats = deptStats
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving admin home information");
            return new AdminHomeDto();
        }
    }

    /// <summary>Gets all departments.</summary>
    public async Task<IEnumerable<DepartmentDto>> GetAllDepartmentsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var departments = await _departmentRepository.GetAllAsync(cancellationToken);
            return _mapper.Map<IEnumerable<DepartmentDto>>(departments);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving departments");
            return Enumerable.Empty<DepartmentDto>();
        }
    }
}
