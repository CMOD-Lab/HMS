using AutoMapper;
using ClinicManagement.Application.DTOs;
using ClinicManagement.Domain.Entities;
using ClinicManagement.Domain.Interfaces.Repositories;
using Microsoft.Extensions.Logging;

namespace ClinicManagement.Application.Services;

/// <summary>Service for staff-related operations.</summary>
public class StaffService
{
    private readonly IStaffRepository _staffRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<StaffService> _logger;

    public StaffService(
        IStaffRepository staffRepository,
        IMapper mapper,
        ILogger<StaffService> logger)
    {
        _staffRepository = staffRepository;
        _mapper = mapper;
        _logger = logger;
    }

    /// <summary>Gets all staff members.</summary>
    public async Task<IEnumerable<StaffListDto>> GetAllStaffAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var staff = await _staffRepository.GetAllAsync(cancellationToken);
            return _mapper.Map<IEnumerable<StaffListDto>>(staff);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all staff");
            return Enumerable.Empty<StaffListDto>();
        }
    }

    /// <summary>Searches staff by name.</summary>
    public async Task<IEnumerable<StaffListDto>> SearchStaffAsync(string searchQuery, CancellationToken cancellationToken = default)
    {
        try
        {
            var staff = await _staffRepository.SearchAsync(searchQuery, cancellationToken);
            return _mapper.Map<IEnumerable<StaffListDto>>(staff);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching staff with query: {Query}", searchQuery);
            return Enumerable.Empty<StaffListDto>();
        }
    }

    /// <summary>Gets staff member by ID.</summary>
    public async Task<StaffDto?> GetStaffByIdAsync(int staffId, CancellationToken cancellationToken = default)
    {
        try
        {
            var staff = await _staffRepository.GetByIdAsync(staffId, cancellationToken);
            return staff == null ? null : _mapper.Map<StaffDto>(staff);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving staff with ID: {StaffId}", staffId);
            return null;
        }
    }

    /// <summary>Adds a new staff member.</summary>
    public async Task<bool> AddStaffAsync(StaffCreateDto dto, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Adding new staff member: {Name}", dto.Name);
            var staff = new OtherStaff
            {
                Name = dto.Name,
                Phone = dto.Phone,
                Address = dto.Address,
                Gender = dto.Gender,
                BirthDate = DateTime.TryParse(dto.BirthDate, out var bd) ? bd : null,
                Salary = dto.Salary,
                HighestQualification = dto.Qualification,
                Designation = dto.Designation
            };
            await _staffRepository.AddAsync(staff, cancellationToken);
            _logger.LogInformation("Staff member added successfully");
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding staff member: {Name}", dto.Name);
            return false;
        }
    }

    /// <summary>Deletes a staff member.</summary>
    public async Task<bool> DeleteStaffAsync(int staffId, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Deleting staff member with ID: {StaffId}", staffId);
            return await _staffRepository.DeleteAsync(staffId, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting staff member with ID: {StaffId}", staffId);
            return false;
        }
    }
}
