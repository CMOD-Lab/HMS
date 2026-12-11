using AutoMapper;
using ClinicManagement.Application.Mappings;
using ClinicManagement.Application.Services;
using ClinicManagement.Domain.Entities;
using ClinicManagement.Domain.Interfaces.Repositories;
using Microsoft.Extensions.Logging;

namespace ClinicManagement.UnitTests.Services;

/// <summary>Unit tests for DoctorService using simple stubs.</summary>
public class DoctorServiceTests
{
    private readonly IMapper _mapper;

    public DoctorServiceTests()
    {
        var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
        _mapper = config.CreateMapper();
    }

    public async Task GetAllActiveDoctorsAsync_ReturnsActiveDoctors()
    {
        // Arrange
        var doctors = new List<Doctor>
        {
            new Doctor
            {
                DoctorId = 1,
                Name = "Dr. Smith",
                BirthDate = new DateTime(1975, 5, 15),
                Gender = 'M',
                Qualification = "MBBS",
                ChargesPerVisit = 100,
                Status = 1,
                Department = new Department { DeptNo = 1, DeptName = "Cardiology" }
            }
        };

        var doctorRepo = new StubDoctorRepository(doctors: doctors);
        var loginRepo = new StubLoginRepository();
        var logger = new StubLogger<DoctorService>();
        var sut = new DoctorService(doctorRepo, loginRepo, _mapper, logger);

        // Act
        var result = await sut.GetAllActiveDoctorsAsync();

        // Assert
        if (!result.Any()) throw new Exception("Expected at least one doctor");
        if (result.First().Name != "Dr. Smith") throw new Exception($"Expected 'Dr. Smith' but got '{result.First().Name}'");
    }

    public async Task DoctorEmailExistsAsync_WhenEmailExists_ReturnsTrue()
    {
        // Arrange
        var doctorRepo = new StubDoctorRepository(emailExists: true);
        var loginRepo = new StubLoginRepository();
        var logger = new StubLogger<DoctorService>();
        var sut = new DoctorService(doctorRepo, loginRepo, _mapper, logger);

        // Act
        var result = await sut.DoctorEmailExistsAsync("existing@email.com");

        // Assert
        if (!result) throw new Exception("Expected email to exist");
    }

    public async Task DeleteDoctorAsync_WhenDoctorExists_ReturnsTrue()
    {
        // Arrange
        var doctorRepo = new StubDoctorRepository(softDeleteResult: true);
        var loginRepo = new StubLoginRepository();
        var logger = new StubLogger<DoctorService>();
        var sut = new DoctorService(doctorRepo, loginRepo, _mapper, logger);

        // Act
        var result = await sut.DeleteDoctorAsync(1);

        // Assert
        if (!result) throw new Exception("Expected delete to succeed");
    }
}

/// <summary>Stub implementation of IDoctorRepository for testing.</summary>
internal class StubDoctorRepository : IDoctorRepository
{
    private readonly IEnumerable<Doctor> _doctors;
    private readonly bool _emailExists;
    private readonly bool _softDeleteResult;

    public StubDoctorRepository(
        IEnumerable<Doctor>? doctors = null,
        bool emailExists = false,
        bool softDeleteResult = false)
    {
        _doctors = doctors ?? new List<Doctor>();
        _emailExists = emailExists;
        _softDeleteResult = softDeleteResult;
    }

    public Task<Doctor?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => Task.FromResult(_doctors.FirstOrDefault(d => d.DoctorId == id));

    public Task<IEnumerable<Doctor>> GetAllActiveAsync(CancellationToken cancellationToken = default)
        => Task.FromResult(_doctors);

    public Task<IEnumerable<Doctor>> SearchAsync(string searchQuery, CancellationToken cancellationToken = default)
        => Task.FromResult(_doctors.Where(d => d.Name.Contains(searchQuery)));

    public Task<IEnumerable<Doctor>> GetByDepartmentAsync(string departmentName, CancellationToken cancellationToken = default)
        => Task.FromResult(_doctors.Where(d => d.Department?.DeptName == departmentName));

    public Task<Doctor> AddAsync(Doctor doctor, CancellationToken cancellationToken = default)
        => Task.FromResult(doctor);

    public Task UpdateAsync(Doctor doctor, CancellationToken cancellationToken = default)
        => Task.CompletedTask;

    public Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default)
        => Task.FromResult(_emailExists);

    public Task<bool> SoftDeleteAsync(int id, CancellationToken cancellationToken = default)
        => Task.FromResult(_softDeleteResult);
}

/// <summary>Stub implementation of ILoginRepository for testing.</summary>
internal class StubLoginRepository : ILoginRepository
{
    public Task<LoginTable?> ValidateLoginAsync(string email, string password, CancellationToken cancellationToken = default)
        => Task.FromResult<LoginTable?>(null);

    public Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default)
        => Task.FromResult(false);

    public Task<LoginTable> AddAsync(LoginTable login, CancellationToken cancellationToken = default)
    {
        login.LoginId = 1;
        return Task.FromResult(login);
    }
}
