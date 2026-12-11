using AutoMapper;
using ClinicManagement.Application.Mappings;
using ClinicManagement.Application.Services;
using ClinicManagement.Domain.Entities;
using ClinicManagement.Domain.Interfaces.Repositories;
using Microsoft.Extensions.Logging;

namespace ClinicManagement.UnitTests.Services;

/// <summary>Unit tests for PatientService using simple stubs.</summary>
public class PatientServiceTests
{
    private readonly IMapper _mapper;

    public PatientServiceTests()
    {
        var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
        _mapper = config.CreateMapper();
    }

    public async Task GetPatientInfoAsync_WhenPatientExists_ReturnsPatientDto()
    {
        // Arrange
        var patient = new Patient
        {
            PatientId = 1,
            Name = "John Doe",
            Phone = "12345678901",
            Address = "123 Main St",
            BirthDate = new DateTime(1990, 1, 1),
            Gender = 'M'
        };

        var repo = new StubPatientRepository(patient);
        var logger = new StubLogger<PatientService>();
        var sut = new PatientService(repo, _mapper, logger);

        // Act
        var result = await sut.GetPatientInfoAsync(1);

        // Assert
        if (result == null) throw new Exception("Expected non-null result");
        if (result.Name != "John Doe") throw new Exception($"Expected 'John Doe' but got '{result.Name}'");
        if (result.PatientId != 1) throw new Exception($"Expected PatientId=1 but got {result.PatientId}");
    }

    public async Task GetPatientInfoAsync_WhenPatientNotFound_ReturnsNull()
    {
        // Arrange
        var repo = new StubPatientRepository(null);
        var logger = new StubLogger<PatientService>();
        var sut = new PatientService(repo, _mapper, logger);

        // Act
        var result = await sut.GetPatientInfoAsync(999);

        // Assert
        if (result != null) throw new Exception("Expected null result");
    }

    public async Task GetAllPatientsAsync_ReturnsAllPatients()
    {
        // Arrange
        var patients = new List<Patient>
        {
            new Patient { PatientId = 1, Name = "Patient One", BirthDate = DateTime.Now.AddYears(-30), Gender = 'M' },
            new Patient { PatientId = 2, Name = "Patient Two", BirthDate = DateTime.Now.AddYears(-25), Gender = 'F' }
        };

        var repo = new StubPatientRepository(null, patients);
        var logger = new StubLogger<PatientService>();
        var sut = new PatientService(repo, _mapper, logger);

        // Act
        var result = await sut.GetAllPatientsAsync();

        // Assert
        if (result.Count() != 2) throw new Exception($"Expected 2 patients but got {result.Count()}");
    }
}

/// <summary>Stub implementation of IPatientRepository for testing.</summary>
internal class StubPatientRepository : IPatientRepository
{
    private readonly Patient? _patient;
    private readonly IEnumerable<Patient> _patients;

    public StubPatientRepository(Patient? patient, IEnumerable<Patient>? patients = null)
    {
        _patient = patient;
        _patients = patients ?? new List<Patient>();
    }

    public Task<Patient?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => Task.FromResult(_patient);

    public Task<IEnumerable<Patient>> GetAllAsync(CancellationToken cancellationToken = default)
        => Task.FromResult(_patients);

    public Task<IEnumerable<Patient>> SearchAsync(string searchQuery, CancellationToken cancellationToken = default)
        => Task.FromResult(_patients.Where(p => p.Name.Contains(searchQuery)));

    public Task<Patient> AddAsync(Patient patient, CancellationToken cancellationToken = default)
        => Task.FromResult(patient);

    public Task UpdateAsync(Patient patient, CancellationToken cancellationToken = default)
        => Task.CompletedTask;

    public Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
        => Task.FromResult(_patient != null);
}

/// <summary>Stub logger for testing.</summary>
internal class StubLogger<T> : ILogger<T>
{
    public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
    public bool IsEnabled(LogLevel logLevel) => false;
    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter) { }
}
