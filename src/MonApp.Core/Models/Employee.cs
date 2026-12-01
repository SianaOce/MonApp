using CommunityToolkit.Mvvm.ComponentModel;

namespace MonApp.Core.Models;

public partial class Employee : ObservableObject
{
    public string CardNumber { get; set; } = "";

    [ObservableProperty]
    private string _firstName = "";

    [ObservableProperty]
    private string _lastName = "";

    [ObservableProperty]
    private string? _login;
}
