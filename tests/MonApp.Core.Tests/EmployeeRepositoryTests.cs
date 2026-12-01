using MonApp.Core.Models;
using MonApp.Core.Repositories;
using Xunit;

namespace MonApp.Core.Tests;

public class EmployeeRepositoryTests : DatabaseTestBase
{
    private readonly EmployeeRepository _repository;

    public EmployeeRepositoryTests()
        => _repository = new EmployeeRepository(Factory);

    [Fact]
    public async Task AddAsync_Then_GetAllAsync_ReturnsEmployee()
    {
        var employee = new Employee
        {
            CardNumber = "000001",
            FirstName = "Jean",
            LastName = "Dupont",
            Login = "jdupont"
        };

        await _repository.AddAsync(employee);

        var all = await _repository.GetAllAsync();
        var loaded = Assert.Single(all);
        Assert.Equal("000001", loaded.CardNumber);
        Assert.Equal("Jean", loaded.FirstName);
        Assert.Equal("Dupont", loaded.LastName);
        Assert.Equal("jdupont", loaded.Login);
    }

    [Fact]
    public async Task UpdateAsync_ModifiesEmployee()
    {
        await _repository.AddAsync(new Employee
        {
            CardNumber = "000002",
            FirstName = "Marie",
            LastName = "Martin"
        });

        var employee = (await _repository.GetAllAsync()).Single();
        employee.Login = "mmartin";
        await _repository.UpdateAsync(employee);

        var reloaded = await _repository.GetByCardNumberAsync("000002");
        Assert.NotNull(reloaded);
        Assert.Equal("mmartin", reloaded.Login);
    }

    [Fact]
    public async Task DeleteAsync_RemovesEmployee()
    {
        await _repository.AddAsync(new Employee
        {
            CardNumber = "000003",
            FirstName = "Paul",
            LastName = "Durand"
        });

        var deleted = await _repository.DeleteAsync("000003");

        Assert.True(deleted);
        Assert.Empty(await _repository.GetAllAsync());
    }
}
