using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MonApp.Core.Models;
using MonApp.Core.Repositories;

namespace MonApp.ViewModels;

public partial class EmployeesViewModel : ObservableObject
{
    private readonly IEmployeeRepository _repository;

    public ObservableCollection<Employee> Employees { get; } = new();

    [ObservableProperty]
    private Employee? _selectedEmployee;

    public EmployeesViewModel(IEmployeeRepository repository)
        => _repository = repository;

    [RelayCommand]
    private async Task RefreshAsync()
    {
        var employees = await _repository.GetAllAsync();

        Employees.Clear();
        foreach (var employee in employees)
            Employees.Add(employee);
    }

    [RelayCommand]
    private async Task AddEmployeeAsync()
    {
        var nextNumber = await NextCardNumberAsync();

        var employee = new Employee
        {
            CardNumber = nextNumber,
            FirstName = "Prénom",
            LastName = "NOM"
        };

        await _repository.AddAsync(employee);
        await RefreshAsync();
        SelectedEmployee = Employees
            .FirstOrDefault(x => x.CardNumber == nextNumber);
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (SelectedEmployee is null)
            return;

        await _repository.UpdateAsync(SelectedEmployee);
        await RefreshAsync();
    }

    [RelayCommand]
    private async Task DeleteAsync()
    {
        if (SelectedEmployee is null)
            return;

        await _repository.DeleteAsync(SelectedEmployee.CardNumber);
        await RefreshAsync();
    }

    private async Task<string> NextCardNumberAsync()
    {
        var employees = await _repository.GetAllAsync();
        var max = employees
            .Select(x => int.TryParse(x.CardNumber, out var value) ? value : 0)
            .DefaultIfEmpty(0)
            .Max();
        return (max + 1).ToString("D6");
    }
}
