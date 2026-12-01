using Microsoft.Data.Sqlite;
using MonApp.Core.Models;
using MonApp.Core.Repositories;
using Xunit;

namespace MonApp.Core.Tests;

public class AuthorizationRepositoryTests : DatabaseTestBase
{
    private readonly EmployeeRepository _employeeRepository;
    private readonly AuthorizationToWorkRepository _authorizationToWorkRepository;
    private readonly AuthorizationRepository _repository;

    public AuthorizationRepositoryTests()
    {
        _employeeRepository = new EmployeeRepository(Factory);
        _authorizationToWorkRepository = new AuthorizationToWorkRepository(Factory);
        _repository = new AuthorizationRepository(Factory);
    }

    [Fact]
    public async Task AddAsync_WithUnknownEmployee_ThrowsBecauseOfForeignKey()
    {
        var authorization = new Authorization
        {
            CardNumber = "999999",
            Id = 1,
            DateOfIssue = new DateTime(2025, 1, 15),
            Level = 2
        };

        await Assert.ThrowsAsync<SqliteException>(
            () => _repository.AddAsync(authorization));
    }

    [Fact]
    public async Task AddAsync_WithKnownEmployeeAndWork_RoundTrips()
    {
        await _employeeRepository.AddAsync(new Employee
        {
            CardNumber = "000010",
            FirstName = "Alice",
            LastName = "Bernard"
        });
        await _authorizationToWorkRepository.AddAsync(new AuthorizationToWork
        {
            Id = 5,
            Name = "Soudure"
        });

        await _repository.AddAsync(new Authorization
        {
            CardNumber = "000010",
            Id = 5,
            DateOfIssue = new DateTime(2025, 6, 1),
            Level = 3
        });

        var authorizations = await _repository.GetByCardNumberAsync("000010");
        var loaded = Assert.Single(authorizations);
        Assert.Equal(5, loaded.Id);
        Assert.Equal(3, loaded.Level);
        Assert.Equal(new DateTime(2025, 6, 1), loaded.DateOfIssue);
    }
}
