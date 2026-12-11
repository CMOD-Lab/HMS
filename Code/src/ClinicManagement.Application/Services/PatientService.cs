using AutoMapper;
using ClinicManagement.Application.DTOs;
using ClinicManagement.Domain.Interfaces.Repositories;
using Microsoft.Extensions.Logging;

namespace ClinicManagement.Application.Services;

/// <summary>Service for patient-related operations.</summary>
public class PatientService
{
    private readonly IPatientRepository _patientRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<PatientService> _logger;

    public PatientService(
        IPatientRepository patientRepository,
        IMapper mapper,
        ILogger<PatientService> logger)
    {
        _patientRepository = patientRepository;
        _mapper = mapper;
        _logger = logger;
    }

    /// <summary>Gets patient information by ID.</summary>
    public async Task<PatientDto?> GetPatientInfoAsync(int patientId, CancellationToken cancellationToken = default)
    {
        try
        {
            var patient = await _patientRepository.GetByIdAsync(patientId, cancellationToken);
            return patient == null ? null : _mapper.Map<PatientDto>(patient);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving patient info for ID: {PatientId}", patientId);
            return null;
        }
    }

    /// <summary>Gets all patients.</summary>
    public async Task<IEnumerable<PatientListDto>> GetAllPatientsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var patients = await _patientRepository.GetAllAsync(cancellationToken);
            return _mapper.Map<IEnumerable<PatientListDto>>(patients);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all patients");
            return Enumerable.Empty<PatientListDto>();
        }
    }

    /// <summary>Searches patients by name.</summary>
    public async Task<IEnumerable<PatientListDto>> SearchPatientsAsync(string searchQuery, CancellationToken cancellationToken = default)
    {
        try
        {
            var patients = await _patientRepository.SearchAsync(searchQuery, cancellationToken);
            return _mapper.Map<IEnumerable<PatientListDto>>(patients);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching patients with query: {Query}", searchQuery);
            return Enumerable.Empty<PatientListDto>();
        }
    }
}
