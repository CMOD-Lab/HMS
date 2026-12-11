using AutoMapper;
using ClinicManagement.Application.DTOs;
using ClinicManagement.Domain.Entities;
using ClinicManagement.Domain.Enums;
using ClinicManagement.Domain.Interfaces.Repositories;
using Microsoft.Extensions.Logging;

namespace ClinicManagement.Application.Services;

/// <summary>Service for appointment-related operations.</summary>
public class AppointmentService
{
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<AppointmentService> _logger;

    public AppointmentService(
        IAppointmentRepository appointmentRepository,
        IMapper mapper,
        ILogger<AppointmentService> logger)
    {
        _appointmentRepository = appointmentRepository;
        _mapper = mapper;
        _logger = logger;
    }

    /// <summary>Gets pending appointments for a doctor.</summary>
    public async Task<IEnumerable<AppointmentDto>> GetPendingAppointmentsAsync(int doctorId, CancellationToken cancellationToken = default)
    {
        try
        {
            var appointments = await _appointmentRepository.GetPendingByDoctorAsync(doctorId, cancellationToken);
            return _mapper.Map<IEnumerable<AppointmentDto>>(appointments);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving pending appointments for doctor: {DoctorId}", doctorId);
            return Enumerable.Empty<AppointmentDto>();
        }
    }

    /// <summary>Gets today's appointments for a doctor.</summary>
    public async Task<IEnumerable<AppointmentDto>> GetTodaysAppointmentsAsync(int doctorId, CancellationToken cancellationToken = default)
    {
        try
        {
            var appointments = await _appointmentRepository.GetTodaysByDoctorAsync(doctorId, cancellationToken);
            return _mapper.Map<IEnumerable<AppointmentDto>>(appointments);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving today's appointments for doctor: {DoctorId}", doctorId);
            return Enumerable.Empty<AppointmentDto>();
        }
    }

    /// <summary>Gets bill history for a patient.</summary>
    public async Task<IEnumerable<AppointmentDto>> GetBillHistoryAsync(int patientId, CancellationToken cancellationToken = default)
    {
        try
        {
            var appointments = await _appointmentRepository.GetBillHistoryByPatientAsync(patientId, cancellationToken);
            return _mapper.Map<IEnumerable<AppointmentDto>>(appointments);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving bill history for patient: {PatientId}", patientId);
            return Enumerable.Empty<AppointmentDto>();
        }
    }

    /// <summary>Gets treatment history for a patient.</summary>
    public async Task<IEnumerable<AppointmentDto>> GetTreatmentHistoryAsync(int patientId, CancellationToken cancellationToken = default)
    {
        try
        {
            var appointments = await _appointmentRepository.GetTreatmentHistoryByPatientAsync(patientId, cancellationToken);
            return _mapper.Map<IEnumerable<AppointmentDto>>(appointments);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving treatment history for patient: {PatientId}", patientId);
            return Enumerable.Empty<AppointmentDto>();
        }
    }

    /// <summary>Gets current appointment for a patient.</summary>
    public async Task<AppointmentDto?> GetCurrentAppointmentAsync(int patientId, CancellationToken cancellationToken = default)
    {
        try
        {
            var appointment = await _appointmentRepository.GetCurrentAppointmentByPatientAsync(patientId, cancellationToken);
            return appointment == null ? null : _mapper.Map<AppointmentDto>(appointment);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving current appointment for patient: {PatientId}", patientId);
            return null;
        }
    }

    /// <summary>Gets pending feedback appointment for a patient.</summary>
    public async Task<AppointmentDto?> GetPendingFeedbackAsync(int patientId, CancellationToken cancellationToken = default)
    {
        try
        {
            var appointment = await _appointmentRepository.GetPendingFeedbackByPatientAsync(patientId, cancellationToken);
            return appointment == null ? null : _mapper.Map<AppointmentDto>(appointment);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving pending feedback for patient: {PatientId}", patientId);
            return null;
        }
    }

    /// <summary>Gets free appointment slots for a doctor.</summary>
    public async Task<IEnumerable<AppointmentDto>> GetFreeSlotsAsync(int doctorId, int patientId, CancellationToken cancellationToken = default)
    {
        try
        {
            var slots = await _appointmentRepository.GetFreeSlotsAsync(doctorId, patientId, cancellationToken);
            return _mapper.Map<IEnumerable<AppointmentDto>>(slots);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving free slots for doctor: {DoctorId}", doctorId);
            return Enumerable.Empty<AppointmentDto>();
        }
    }

    /// <summary>Books an appointment.</summary>
    public async Task<bool> BookAppointmentAsync(AppointmentCreateDto dto, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Booking appointment for patient: {PatientId} with doctor: {DoctorId}", dto.PatientId, dto.DoctorId);
            var appointment = new Appointment
            {
                DoctorId = dto.DoctorId,
                PatientId = dto.PatientId,
                AppointmentStatus = AppointmentStatus.Pending,
                DoctorNotification = 2,
                PatientNotification = 2,
                FeedbackStatus = 2
            };
            await _appointmentRepository.AddAsync(appointment, cancellationToken);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error booking appointment");
            return false;
        }
    }

    /// <summary>Approves an appointment.</summary>
    public async Task<bool> ApproveAppointmentAsync(int appointmentId, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Approving appointment: {AppointmentId}", appointmentId);
            var appointment = await _appointmentRepository.GetByIdAsync(appointmentId, cancellationToken);
            if (appointment == null) return false;

            appointment.AppointmentStatus = AppointmentStatus.Approved;
            appointment.DoctorNotification = 1;
            appointment.PatientNotification = 2;
            await _appointmentRepository.UpdateAsync(appointment, cancellationToken);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error approving appointment: {AppointmentId}", appointmentId);
            return false;
        }
    }

    /// <summary>Deletes an appointment.</summary>
    public async Task<bool> DeleteAppointmentAsync(int appointmentId, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Deleting appointment: {AppointmentId}", appointmentId);
            await _appointmentRepository.DeleteAsync(appointmentId, cancellationToken);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting appointment: {AppointmentId}", appointmentId);
            return false;
        }
    }

    /// <summary>Updates prescription for an appointment.</summary>
    public async Task<bool> UpdatePrescriptionAsync(PrescriptionUpdateDto dto, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Updating prescription for appointment: {AppointmentId}", dto.AppointmentId);
            var appointment = await _appointmentRepository.GetByIdAsync(dto.AppointmentId, cancellationToken);
            if (appointment == null) return false;

            appointment.Disease = dto.Disease;
            appointment.Progress = dto.Progress;
            appointment.Prescription = dto.Prescription;
            await _appointmentRepository.UpdateAsync(appointment, cancellationToken);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating prescription for appointment: {AppointmentId}", dto.AppointmentId);
            return false;
        }
    }

    /// <summary>Marks appointment as paid and completed.</summary>
    public async Task<bool> MarkAsPaidAsync(int doctorId, int appointmentId, CancellationToken cancellationToken = default)
    {
        try
        {
            var appointment = await _appointmentRepository.GetByIdAsync(appointmentId, cancellationToken);
            if (appointment == null) return false;

            appointment.BillStatus = BillStatus.Paid;
            appointment.AppointmentStatus = AppointmentStatus.Completed;
            appointment.FeedbackStatus = 2;
            await _appointmentRepository.UpdateAsync(appointment, cancellationToken);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error marking appointment as paid: {AppointmentId}", appointmentId);
            return false;
        }
    }

    /// <summary>Marks appointment as unpaid and completed.</summary>
    public async Task<bool> MarkAsUnpaidAsync(int doctorId, int appointmentId, CancellationToken cancellationToken = default)
    {
        try
        {
            var appointment = await _appointmentRepository.GetByIdAsync(appointmentId, cancellationToken);
            if (appointment == null) return false;

            appointment.BillStatus = BillStatus.Unpaid;
            appointment.AppointmentStatus = AppointmentStatus.Completed;
            await _appointmentRepository.UpdateAsync(appointment, cancellationToken);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error marking appointment as unpaid: {AppointmentId}", appointmentId);
            return false;
        }
    }

    /// <summary>Stores feedback for an appointment.</summary>
    public async Task<bool> StoreFeedbackAsync(int appointmentId, CancellationToken cancellationToken = default)
    {
        try
        {
            var appointment = await _appointmentRepository.GetByIdAsync(appointmentId, cancellationToken);
            if (appointment == null) return false;

            appointment.FeedbackStatus = 1;
            await _appointmentRepository.UpdateAsync(appointment, cancellationToken);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error storing feedback for appointment: {AppointmentId}", appointmentId);
            return false;
        }
    }

    /// <summary>Gets appointment history for a doctor.</summary>
    public async Task<IEnumerable<AppointmentDto>> GetDoctorHistoryAsync(int doctorId, CancellationToken cancellationToken = default)
    {
        try
        {
            var appointments = await _appointmentRepository.GetHistoryByDoctorAsync(doctorId, cancellationToken);
            return _mapper.Map<IEnumerable<AppointmentDto>>(appointments);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving history for doctor: {DoctorId}", doctorId);
            return Enumerable.Empty<AppointmentDto>();
        }
    }
}
